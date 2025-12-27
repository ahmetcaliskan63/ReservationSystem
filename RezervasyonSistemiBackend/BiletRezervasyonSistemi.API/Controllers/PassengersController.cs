using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiletRezervasyonSistemi.Data;
using BiletRezervasyonSistemi.Shared.DTOs;

namespace BiletRezervasyonSistemi.API.Controllers;

/// <summary>
/// Yolcu işlemleri için API Controller
/// </summary>
[Route("api/passengers")]
[ApiController]
public class PassengersController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PassengersController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/passengers
    /// <summary>
    /// Tüm yolcuları listeler
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PassengerDto>>> GetPassengers()
    {
        var passengers = await _context.Passengers
            .Select(p => new PassengerDto
            {
                Id = p.Id,
                Ad = p.Ad,
                Soyad = p.Soyad,
                Eposta = p.Eposta,
                TCKimlikNo = p.TCKimlikNo,
                Telefon = p.Telefon
            })
            .ToListAsync();

        return Ok(passengers);
    }

    // GET: api/passengers/5
    /// <summary>
    /// Belirli bir yolcuyu getirir
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PassengerDto>> GetPassenger(int id)
    {
        var passenger = await _context.Passengers
            .Where(p => p.Id == id)
            .Select(p => new PassengerDto
            {
                Id = p.Id,
                Ad = p.Ad,
                Soyad = p.Soyad,
                Eposta = p.Eposta,
                TCKimlikNo = p.TCKimlikNo,
                Telefon = p.Telefon
            })
            .FirstOrDefaultAsync();

        if (passenger == null)
        {
            return NotFound(new { message = $"Yolcu bulunamadı (ID: {id})" });
        }

        return Ok(passenger);
    }
}
