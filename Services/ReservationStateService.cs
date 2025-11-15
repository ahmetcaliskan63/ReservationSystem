using BiletRezervasyonSistemi.Models;

namespace BiletRezervasyonSistemi.Services;

public class ReservationStateService
{
    private readonly ILocalStorageService _localStorage;
    private const string SELECTED_TRIP_KEY = "selectedTrip";
    private const string SELECTED_SEATS_KEY = "selectedSeats";
    private const string PASSENGER_KEY = "passenger";
    private const string RESERVATION_CODE_KEY = "reservationCode";
    private const string RESERVED_SEATS_PREFIX = "reservedSeats_";

    private Trip? _selectedTrip;
    private List<Seat> _selectedSeats = new();
    private Passenger? _passenger;
    private string _reservationCode = string.Empty;

    public event Action? StateChanged;

    public ReservationStateService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    // Seçilen Sefer
    public Trip? SelectedTrip
    {
        get => _selectedTrip;
        private set
        {
            _selectedTrip = value;
            StateChanged?.Invoke();
        }
    }

    // Seçilen Koltuklar
    public List<Seat> SelectedSeats
    {
        get => _selectedSeats;
        private set
        {
            _selectedSeats = value ?? new List<Seat>();
            StateChanged?.Invoke();
        }
    }

    // Yolcu Bilgileri
    public Passenger? Passenger
    {
        get => _passenger;
        private set
        {
            _passenger = value;
            StateChanged?.Invoke();
        }
    }

    // Rezervasyon Kodu
    public string ReservationCode
    {
        get => _reservationCode;
        private set
        {
            _reservationCode = value;
            StateChanged?.Invoke();
        }
    }


    public async Task LoadStateAsync()
    {
        try
        {
            SelectedTrip = await _localStorage.GetItemAsync<Trip>(SELECTED_TRIP_KEY);
            SelectedSeats = await _localStorage.GetItemAsync<List<Seat>>(SELECTED_SEATS_KEY) ?? new List<Seat>();
            Passenger = await _localStorage.GetItemAsync<Passenger>(PASSENGER_KEY);
            ReservationCode = await _localStorage.GetItemAsync<string>(RESERVATION_CODE_KEY) ?? string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"State yükleme hatası: {ex.Message}");
        }
    }

    // Seçilen seferi ayarlar ve localStorage'a kaydeder

    public async Task SetSelectedTripAsync(Trip trip)
    {
        SelectedTrip = trip;
        await _localStorage.SetItemAsync(SELECTED_TRIP_KEY, trip);
    }

    
    // Seçilen koltukları ayarlar ve localStorage'a kaydeder
    
    public async Task SetSelectedSeatsAsync(List<Seat> seats)
    {
        SelectedSeats = seats ?? new List<Seat>();
        await _localStorage.SetItemAsync(SELECTED_SEATS_KEY, seats);
    }

 
    // Yolcu bilgilerini ayarlar ve localStorage'a kaydeder

    public async Task SetPassengerAsync(Passenger? passenger)
    {
        Passenger = passenger;
        if (passenger != null)
        {
            await _localStorage.SetItemAsync(PASSENGER_KEY, passenger);
        }
        else
        {
            await _localStorage.RemoveItemAsync(PASSENGER_KEY);
        }
    }

    // Rezervasyon kodunu ayarlar ve localStorage'a kaydeder
   
    public async Task SetReservationCodeAsync(string code)
    {
        ReservationCode = code;
        await _localStorage.SetItemAsync(RESERVATION_CODE_KEY, code);
    }

    // Tüm rezervasyon verilerini temizler
    public async Task ClearReservationAsync()
    {
        SelectedTrip = null;
        SelectedSeats = new List<Seat>();
        Passenger = null;
        ReservationCode = string.Empty;

        await _localStorage.RemoveItemAsync(SELECTED_TRIP_KEY);
        await _localStorage.RemoveItemAsync(SELECTED_SEATS_KEY);
        await _localStorage.RemoveItemAsync(PASSENGER_KEY);
        await _localStorage.RemoveItemAsync(RESERVATION_CODE_KEY);
    }

    
    // Rezervasyon durumunu kontrol eder
    public bool HasActiveReservation()
    {
        return SelectedTrip != null && SelectedSeats.Any();
    }

    // Belirli bir sefer için rezerve edilmiş koltuk numaralarını getirir
    
    public async Task<List<int>> GetReservedSeatsForTripAsync(string tripId)
    {
        try
        {
            var key = $"{RESERVED_SEATS_PREFIX}{tripId}";
            var reservedSeats = await _localStorage.GetItemAsync<List<int>>(key);
            return reservedSeats ?? new List<int>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Rezerve koltuklar yüklenirken hata: {ex.Message}");
            return new List<int>();
        }
    }

    
    // Belirli bir sefer için koltukları rezerve eder
    
    public async Task ReserveSeatsForTripAsync(string tripId, List<Seat> seats)
    {
        try
        {
            var key = $"{RESERVED_SEATS_PREFIX}{tripId}";
            var seatNumbers = seats.Select(s => s.SeatNumber).ToList();
            await _localStorage.SetItemAsync(key, seatNumbers);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Koltuklar rezerve edilirken hata: {ex.Message}");
        }
    }
}

