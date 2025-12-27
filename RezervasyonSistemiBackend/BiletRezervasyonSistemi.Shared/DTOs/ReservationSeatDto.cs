namespace BiletRezervasyonSistemi.Shared.DTOs;

/// <summary>
/// ReservationSeat Data Transfer Object
/// </summary>
public class ReservationSeatDto
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public int SeatNumber { get; set; }
    public int PassengerId { get; set; }
    
    // Navigation properties
    public PassengerDto? Passenger { get; set; }
}
