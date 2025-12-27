namespace BiletRezervasyonSistemi.Shared.DTOs;

/// <summary>
/// Trip Data Transfer Object
/// </summary>
public class TripDto
{
    public int Id { get; set; }
    public string Firma { get; set; } = string.Empty;
    public string KalkisSehri { get; set; } = string.Empty;
    public string VarisSehri { get; set; } = string.Empty;
    public DateTime KalkisZamani { get; set; }
    public decimal Fiyat { get; set; }
    public string OtobusTipi { get; set; } = string.Empty;
    public int KoltukSayisi { get; set; }
}
