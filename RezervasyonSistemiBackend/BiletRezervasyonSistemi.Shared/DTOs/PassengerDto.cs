namespace BiletRezervasyonSistemi.Shared.DTOs;

/// <summary>
/// Passenger Data Transfer Object
/// </summary>
public class PassengerDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string TCKimlikNo { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
}
