using System.Net.Http.Json;
using BiletRezervasyonSistemi.Models;

namespace BiletRezervasyonSistemi.Services;

// Otobüs seferleri için servis sınıfı
public class TripService
{
    private readonly HttpClient _httpClient;

    public TripService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // wwwroot/data/trips.json dosyasından tüm seferleri asenkron olarak okur
   
    public async Task<List<Trip>> GetTripsAsync()
    {
        try
        {
            // Backend API'den seferleri çek
            var trips = await _httpClient.GetFromJsonAsync<List<Trip>>("api/trips");
            return trips ?? new List<Trip>();
        }
        catch (Exception ex)
        {
            // Hata durumunda boş liste döndür
            Console.WriteLine($"Seferler yüklenirken hata oluştu: {ex.Message}");
            return new List<Trip>();
        }
    }
}

