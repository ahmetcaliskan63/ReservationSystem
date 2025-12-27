using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletRezervasyonSistemi.Data;
using BiletRezervasyonSistemi.Shared.DTOs;

namespace BiletRezervasyonSistemi.API.Controllers;

/// <summary>
/// Sefer işlemleri için API Controller
/// </summary>
[Route("api/trips")]
[ApiController]
public class TripsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TripsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/trips
    /// <summary>
    /// Tüm seferleri listeler
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TripDto>>> GetTrips()
    {
        var trips = await _context.Trips
            .Select(t => new TripDto
            {
                Id = t.Id,
                Firma = t.Firma,
                KalkisSehri = t.KalkisSehri,
                VarisSehri = t.VarisSehri,
                KalkisZamani = t.KalkisZamani,
                Fiyat = t.Fiyat,
                OtobusTipi = t.OtobusTipi,
                KoltukSayisi = t.KoltukSayisi
            })
            .ToListAsync();

        return Ok(trips);
    }

    // GET: api/trips/5
    /// <summary>
    /// Belirli bir seferi getirir
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TripDto>> GetTrip(int id)
    {
        var trip = await _context.Trips
            .Where(t => t.Id == id)
            .Select(t => new TripDto
            {
                Id = t.Id,
                Firma = t.Firma,
                KalkisSehri = t.KalkisSehri,
                VarisSehri = t.VarisSehri,
                KalkisZamani = t.KalkisZamani,
                Fiyat = t.Fiyat,
                OtobusTipi = t.OtobusTipi,
                KoltukSayisi = t.KoltukSayisi
            })
            .FirstOrDefaultAsync();

        if (trip == null)
        {
            return NotFound(new { message = $"Sefer bulunamadı (ID: {id})" });
        }

        return Ok(trip);
    }

    // GET: api/trips/search?from=Istanbul&to=Ankara&date=2025-11-05
    /// <summary>
    /// Sefer arama - kalkış, varış ve tarih filtresi
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<TripDto>>> SearchTrips(
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery] DateTime? date)
    {
        var query = _context.Trips.AsQueryable();

        if (!string.IsNullOrWhiteSpace(from))
        {
            query = query.Where(t => t.KalkisSehri.Contains(from));
        }

        if (!string.IsNullOrWhiteSpace(to))
        {
            query = query.Where(t => t.VarisSehri.Contains(to));
        }

        if (date.HasValue)
        {
            query = query.Where(t => t.KalkisZamani.Date == date.Value.Date);
        }

        var trips = await query
            .Select(t => new TripDto
            {
                Id = t.Id,
                Firma = t.Firma,
                KalkisSehri = t.KalkisSehri,
                VarisSehri = t.VarisSehri,
                KalkisZamani = t.KalkisZamani,
                Fiyat = t.Fiyat,
                OtobusTipi = t.OtobusTipi,
                KoltukSayisi = t.KoltukSayisi
            })
            .ToListAsync();

        return Ok(trips);
    }

    // GET: api/trips/5/available-seats
    /// <summary>
    /// Belirli bir seferin müsait koltuk numaralarını getirir
    /// </summary>
    [HttpGet("{id}/available-seats")]
    public async Task<ActionResult<List<int>>> GetAvailableSeats(int id)
    {
        var trip = await _context.Trips.FindAsync(id);
        if (trip == null)
        {
            return NotFound(new { message = $"Sefer bulunamadı (ID: {id})" });
        }

        // Rezerve edilmiş koltuk numaralarını al
        var reservedSeats = await _context.ReservationSeats
            .Where(rs => rs.Reservation.TripId == id && rs.Reservation.Status == Shared.Enums.ReservationStatus.Active)
            .Select(rs => rs.SeatNumber)
            .ToListAsync();

        // Tüm koltuk numaraları
        var allSeats = Enumerable.Range(1, trip.KoltukSayisi).ToList();

        // Müsait koltuklar
        var availableSeats = allSeats.Except(reservedSeats).ToList();

        return Ok(availableSeats);
    }
}
