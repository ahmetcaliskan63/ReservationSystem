namespace BiletRezervasyonSistemi.Models;

// Koltuk durumu enum'ı
public enum SeatStatus
{
    Empty,      // Boş koltuk
    Occupied,   // Dolu koltuk
    Selected    // Seçili koltuk
}

/// Koltuk modeli
public class Seat
{
    public int SeatNumber { get; set; }
    public SeatStatus Status { get; set; } = SeatStatus.Empty;
    public string Position { get; set; } = string.Empty; // "left", "right", "aisle"
    public int Row { get; set; }
    public int Column { get; set; }
    public Passenger? Passenger { get; set; }
}

