namespace BiletRezervasyonSistemi.Models;
// Otobüs seferi veri modeli
public class Trip
{
    public string Id { get; set; } = string.Empty;
    public string Firma { get; set; } = string.Empty;
    public string KalkisSehri { get; set; } = string.Empty;
    public string VarisSehri { get; set; } = string.Empty;
    public DateTime KalkisZamani { get; set; }
    public decimal Fiyat { get; set; }
    public string OtobusTipi { get; set; } = string.Empty;
    public int KoltukSayisi { get; set; }
}

