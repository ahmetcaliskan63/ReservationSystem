namespace BiletRezervasyonSistemi.Data.Entities;

/// <summary>
/// Otobüs seferi entity'si
/// </summary>
public class Trip
{
    public int Id { get; set; }
    
    public string Firma { get; set; } = string.Empty;
    
    public string KalkisSehri { get; set; } = string.Empty;
    
    public string VarisSehri { get; set; } = string.Empty;
    
    public DateTime KalkisZamani { get; set; }
    
    public decimal Fiyat { get; set; }
    
    public string OtobusTipi { get; set; } = string.Empty; // "2+1" veya "2+2"
    
    public int KoltukSayisi { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    // Navigation Properties
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
