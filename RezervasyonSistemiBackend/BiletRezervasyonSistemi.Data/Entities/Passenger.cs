namespace BiletRezervasyonSistemi.Data.Entities;

/// <summary>
/// Yolcu entity'si
/// </summary>
public class Passenger
{
    public int Id { get; set; }
    
    public string Ad { get; set; } = string.Empty;
    
    public string Soyad { get; set; } = string.Empty;
    
    public string Eposta { get; set; } = string.Empty;
    
    public string TCKimlikNo { get; set; } = string.Empty;
    
    public string Telefon { get; set; } = string.Empty;
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    // Navigation Properties
    public ICollection<ReservationSeat> ReservationSeats { get; set; } = new List<ReservationSeat>();
}
