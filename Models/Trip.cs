namespace BiletRezervasyonSistemi.Models;
// Otobüs seferi veri modeli
public class Trip
{
    public int Id { get; set; } // API'den int olarak geliyor
    public string Firma { get; set; } = string.Empty;
    public string KalkisSehri { get; set; } = string.Empty;
    public string VarisSehri { get; set; } = string.Empty;
    public DateTime KalkisZamani { get; set; }
    public decimal Fiyat { get; set; }
    public string OtobusTipi { get; set; } = string.Empty;
    public int KoltukSayisi { get; set; }
}

