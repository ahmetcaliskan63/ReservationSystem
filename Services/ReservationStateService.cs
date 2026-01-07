using BiletRezervasyonSistemi.Models;
using System.Net.Http.Json;

namespace BiletRezervasyonSistemi.Services;

public class ReservationStateService
{
    private readonly ILocalStorageService _localStorage;
    private readonly IHttpClientFactory _clientFactory;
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

    public ReservationStateService(ILocalStorageService localStorage, IHttpClientFactory clientFactory)
    {
        _localStorage = localStorage;
        _clientFactory = clientFactory;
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

    // Belirli bir sefer için rezerve edilmiş koltuk numaralarını API'den getirir
    public async Task<List<int>> GetReservedSeatsForTripAsync(int tripId)
    {
        try
        {
            // Backend API client'ını oluştur
            var client = _clientFactory.CreateClient("BackendApi");

            // Backend API'den müsait koltukları çek
            var availableSeats = await client.GetFromJsonAsync<List<int>>($"api/trips/{tripId}/available-seats");
            
            if (availableSeats == null || !availableSeats.Any())
                return new List<int>();
            
            // Tüm koltuk numaralarını al (sefer bilgisinden)
            if (SelectedTrip != null && SelectedTrip.Id == tripId)
            {
                var allSeats = Enumerable.Range(1, SelectedTrip.KoltukSayisi).ToList();
                // Müsait olmayanlar = rezerve edilmiş
                var reservedSeats = allSeats.Except(availableSeats).ToList();
                return reservedSeats;
            }
            
            return new List<int>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Rezerve koltuklar yüklenirken hata: {ex.Message}");
            return new List<int>();
        }
    }

    // Backend API'ye rezervasyon gönderir
    public async Task<bool> CreateReservationAsync()
    {
        try
        {
            if (SelectedTrip == null || !SelectedSeats.Any())
            {
                Console.WriteLine("Rezervasyon oluşturulamadı: Sefer veya koltuk seçilmemiş");
                return false;
            }

            // CreateReservationDto oluştur
            var reservationDto = new
            {
                TripId = SelectedTrip.Id,
                SeatPassengers = SelectedSeats.Select(seat => new
                {
                    SeatNumber = seat.SeatNumber,
                    Passenger = new
                    {
                        Ad = seat.Passenger?.Ad ?? "",
                        Soyad = seat.Passenger?.Soyad ?? "",
                        Eposta = seat.Passenger?.Eposta ?? "",
                        TCKimlikNo = seat.Passenger?.TCKimlikNo ?? "",
                        Telefon = seat.Passenger?.Telefon ?? ""
                    }
                }).ToList()
            };

            // Backend API client'ını oluştur
            var client = _clientFactory.CreateClient("BackendApi");

            // API'ye POST isteği gönder
            var response = await client.PostAsJsonAsync("api/reservations", reservationDto);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<ReservationResponse>();
                if (result != null)
                {
                    await SetReservationCodeAsync(result.ReservationCode);
                    Console.WriteLine($"Rezervasyon başarılı! Kod: {result.ReservationCode}");
                    return true;
                }
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Rezervasyon hatası: {error}");
            }
            
            return false;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Rezervasyon oluşturulurken hata: {ex.Message}");
            return false;
        }
    }

    // Rezervasyon response için basit model
    private class ReservationResponse
    {
        public string ReservationCode { get; set; } = string.Empty;
    }
}

