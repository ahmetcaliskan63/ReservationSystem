using BiletRezervasyonSistemi.Shared.Enums;

namespace BiletRezervasyonSistemi.Shared.DTOs;

/// <summary>
/// Reservation Data Transfer Object
/// </summary>
public class ReservationDto
{
    public int Id { get; set; }
    public string ReservationCode { get; set; } = string.Empty;
    public int TripId { get; set; }
    public DateTime ReservationDate { get; set; }
    public decimal TotalAmount { get; set; }
    public ReservationStatus Status { get; set; }
    
    // Navigation properties
    public TripDto? Trip { get; set; }
    public List<ReservationSeatDto> ReservationSeats { get; set; } = new();
}
