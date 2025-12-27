using BiletRezervasyonSistemi.Shared.Enums;

namespace BiletRezervasyonSistemi.Data.Entities;

/// <summary>
/// Rezervasyon entity'si
/// </summary>
public class Reservation
{
    public int Id { get; set; }
    
    public string ReservationCode { get; set; } = string.Empty; // PNR kodu
    
    public int TripId { get; set; }
    
    public DateTime ReservationDate { get; set; } = DateTime.Now;
    
    public decimal TotalAmount { get; set; }
    
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;
    
    // Navigation Properties
    public Trip Trip { get; set; } = null!;
    
    public ICollection<ReservationSeat> ReservationSeats { get; set; } = new List<ReservationSeat>();
}
