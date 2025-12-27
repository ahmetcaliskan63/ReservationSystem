namespace BiletRezervasyonSistemi.Shared.Enums;

/// <summary>
/// Koltuk durumu enum'ı
/// </summary>
public enum SeatStatus
{
    /// <summary>
    /// Boş koltuk
    /// </summary>
    Empty = 0,
    
    /// <summary>
    /// Dolu koltuk (rezerve edilmiş)
    /// </summary>
    Occupied = 1,
    
    /// <summary>
    /// Seçili koltuk (henüz rezerve edilmemiş)
    /// </summary>
    Selected = 2
}

/// <summary>
/// Rezervasyon durumu enum'ı
/// </summary>
public enum ReservationStatus
{
    /// <summary>
    /// Aktif rezervasyon
    /// </summary>
    Active = 0,
    
    /// <summary>
    /// İptal edilmiş rezervasyon
    /// </summary>
    Cancelled = 1,
    
    /// <summary>
    /// Tamamlanmış rezervasyon
    /// </summary>
    Completed = 2
}
