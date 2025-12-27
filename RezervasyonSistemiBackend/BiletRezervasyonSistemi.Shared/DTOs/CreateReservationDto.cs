namespace BiletRezervasyonSistemi.Shared.DTOs;

/// <summary>
/// Rezervasyon oluşturma için DTO
/// </summary>
public class CreateReservationDto
{
    public int TripId { get; set; }
    public List<SeatPassengerDto> SeatPassengers { get; set; } = new();
}

/// <summary>
/// Koltuk ve yolcu bilgisi
/// </summary>
public class SeatPassengerDto
{
    public int SeatNumber { get; set; }
    public PassengerDto Passenger { get; set; } = new();
}
