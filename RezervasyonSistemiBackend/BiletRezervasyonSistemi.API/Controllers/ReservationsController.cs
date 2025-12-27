using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletRezervasyonSistemi.Data;
using BiletRezervasyonSistemi.Data.Entities;
using BiletRezervasyonSistemi.Shared.DTOs;
using BiletRezervasyonSistemi.Shared.Enums;

namespace BiletRezervasyonSistemi.API.Controllers;

/// <summary>
/// Rezervasyon işlemleri için API Controller
/// </summary>
[Route("api/reservations")]
[ApiController]
public class ReservationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReservationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/reservations
    /// <summary>
    /// Tüm rezervasyonları listeler
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReservationDto>>> GetReservations()
    {
        var reservations = await _context.Reservations
            .Include(r => r.Trip)
            .Include(r => r.ReservationSeats)
                .ThenInclude(rs => rs.Passenger)
            .Select(r => new ReservationDto
            {
                Id = r.Id,
                ReservationCode = r.ReservationCode,
                TripId = r.TripId,
                ReservationDate = r.ReservationDate,
                TotalAmount = r.TotalAmount,
                Status = r.Status,
                Trip = new TripDto
                {
                    Id = r.Trip.Id,
                    Firma = r.Trip.Firma,
                    KalkisSehri = r.Trip.KalkisSehri,
                    VarisSehri = r.Trip.VarisSehri,
                    KalkisZamani = r.Trip.KalkisZamani,
                    Fiyat = r.Trip.Fiyat,
                    OtobusTipi = r.Trip.OtobusTipi,
                    KoltukSayisi = r.Trip.KoltukSayisi
                },
                ReservationSeats = r.ReservationSeats.Select(rs => new ReservationSeatDto
                {
                    Id = rs.Id,
                    ReservationId = rs.ReservationId,
                    SeatNumber = rs.SeatNumber,
                    PassengerId = rs.PassengerId,
                    Passenger = new PassengerDto
                    {
                        Id = rs.Passenger.Id,
                        Ad = rs.Passenger.Ad,
                        Soyad = rs.Passenger.Soyad,
                        Eposta = rs.Passenger.Eposta,
                        TCKimlikNo = rs.Passenger.TCKimlikNo,
                        Telefon = rs.Passenger.Telefon
                    }
                }).ToList()
            })
            .ToListAsync();

        return Ok(reservations);
    }

    // GET: api/reservations/ABC123456
    /// <summary>
    /// Rezervasyon kodu ile rezervasyon getirir
    /// </summary>
    [HttpGet("{code}")]
    public async Task<ActionResult<ReservationDto>> GetReservation(string code)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Trip)
            .Include(r => r.ReservationSeats)
                .ThenInclude(rs => rs.Passenger)
            .Where(r => r.ReservationCode == code)
            .Select(r => new ReservationDto
            {
                Id = r.Id,
                ReservationCode = r.ReservationCode,
                TripId = r.TripId,
                ReservationDate = r.ReservationDate,
                TotalAmount = r.TotalAmount,
                Status = r.Status,
                Trip = new TripDto
                {
                    Id = r.Trip.Id,
                    Firma = r.Trip.Firma,
                    KalkisSehri = r.Trip.KalkisSehri,
                    VarisSehri = r.Trip.VarisSehri,
                    KalkisZamani = r.Trip.KalkisZamani,
                    Fiyat = r.Trip.Fiyat,
                    OtobusTipi = r.Trip.OtobusTipi,
                    KoltukSayisi = r.Trip.KoltukSayisi
                },
                ReservationSeats = r.ReservationSeats.Select(rs => new ReservationSeatDto
                {
                    Id = rs.Id,
                    ReservationId = rs.ReservationId,
                    SeatNumber = rs.SeatNumber,
                    PassengerId = rs.PassengerId,
                    Passenger = new PassengerDto
                    {
                        Id = rs.Passenger.Id,
                        Ad = rs.Passenger.Ad,
                        Soyad = rs.Passenger.Soyad,
                        Eposta = rs.Passenger.Eposta,
                        TCKimlikNo = rs.Passenger.TCKimlikNo,
                        Telefon = rs.Passenger.Telefon
                    }
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (reservation == null)
        {
            return NotFound(new { message = $"Rezervasyon bulunamadı (Kod: {code})" });
        }

        return Ok(reservation);
    }

    // POST: api/reservations
    /// <summary>
    /// Yeni rezervasyon oluşturur
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ReservationDto>> CreateReservation(CreateReservationDto dto)
    {
        // Sefer kontrolü
        var trip = await _context.Trips.FindAsync(dto.TripId);
        if (trip == null)
        {
            return NotFound(new { message = $"Sefer bulunamadı (ID: {dto.TripId})" });
        }

        // Koltuk müsaitlik kontrolü
        var reservedSeats = await _context.ReservationSeats
            .Where(rs => rs.Reservation.TripId == dto.TripId && rs.Reservation.Status == ReservationStatus.Active)
            .Select(rs => rs.SeatNumber)
            .ToListAsync();

        var requestedSeats = dto.SeatPassengers.Select(sp => sp.SeatNumber).ToList();
        var unavailableSeats = requestedSeats.Intersect(reservedSeats).ToList();

        if (unavailableSeats.Any())
        {
            return BadRequest(new { message = $"Şu koltuklar dolu: {string.Join(", ", unavailableSeats)}" });
        }

        // Rezervasyon kodu üret
        var reservationCode = GenerateReservationCode();

        // Toplam tutar hesapla
        var totalAmount = trip.Fiyat * dto.SeatPassengers.Count;

        // Rezervasyon oluştur
        var reservation = new Reservation
        {
            ReservationCode = reservationCode,
            TripId = dto.TripId,
            ReservationDate = DateTime.Now,
            TotalAmount = totalAmount,
            Status = ReservationStatus.Active
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        // Yolcular ve koltuklar
        foreach (var seatPassenger in dto.SeatPassengers)
        {
            // Yolcu oluştur
            var passenger = new Passenger
            {
                Ad = seatPassenger.Passenger.Ad,
                Soyad = seatPassenger.Passenger.Soyad,
                Eposta = seatPassenger.Passenger.Eposta,
                TCKimlikNo = seatPassenger.Passenger.TCKimlikNo,
                Telefon = seatPassenger.Passenger.Telefon,
                CreatedDate = DateTime.Now
            };

            _context.Passengers.Add(passenger);
            await _context.SaveChangesAsync();

            // Rezervasyon-Koltuk ilişkisi
            var reservationSeat = new ReservationSeat
            {
                ReservationId = reservation.Id,
                SeatNumber = seatPassenger.SeatNumber,
                PassengerId = passenger.Id,
                CreatedDate = DateTime.Now
            };

            _context.ReservationSeats.Add(reservationSeat);
        }

        await _context.SaveChangesAsync();

        // Başarılı yanıt döndür
        return Ok(new { ReservationCode = reservationCode });
    }

    // PUT: api/reservations/ABC123456/cancel
    /// <summary>
    /// Rezervasyonu iptal eder
    /// </summary>
    [HttpPut("{code}/cancel")]
    public async Task<IActionResult> CancelReservation(string code)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.ReservationCode == code);

        if (reservation == null)
        {
            return NotFound(new { message = $"Rezervasyon bulunamadı (Kod: {code})" });
        }

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            return BadRequest(new { message = "Rezervasyon zaten iptal edilmiş" });
        }

        reservation.Status = ReservationStatus.Cancelled;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Rezervasyon başarıyla iptal edildi", code = code });
    }

    /// <summary>
    /// PNR formatında rezervasyon kodu üretir
    /// </summary>
    private string GenerateReservationCode()
    {
        return $"PNR{DateTime.Now:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
    }
}
