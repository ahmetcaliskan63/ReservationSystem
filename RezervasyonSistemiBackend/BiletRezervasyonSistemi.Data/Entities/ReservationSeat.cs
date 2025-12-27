namespace BiletRezervasyonSistemi.Data.Entities;

/// <summary>
/// Rezervasyon-Koltuk ilişki tablosu (Junction Table)
/// Bir rezervasyonda birden fazla koltuk olabilir, her koltukta bir yolcu vardır
/// </summary>
public class ReservationSeat
{
    public int Id { get; set; }
    
    public int ReservationId { get; set; }
    
    public int SeatNumber { get; set; } // Koltuk numarası (1-40 arası)
    
    public int PassengerId { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    // Navigation Properties
    public Reservation Reservation { get; set; } = null!;
    
    public Passenger Passenger { get; set; } = null!;
}
