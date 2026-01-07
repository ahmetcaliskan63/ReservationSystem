using System.Net.Http;
using System.Net.Http.Json;
using BiletRezervasyonSistemi.Models;

namespace BiletRezervasyonSistemi.Services;

// Otobüs seferleri için servis sınıfı
public class TripService
{
    private readonly HttpClient _localClient;
    private readonly IHttpClientFactory _clientFactory;

    public TripService(HttpClient localClient, IHttpClientFactory clientFactory)
    {
        _localClient = localClient;
        _clientFactory = clientFactory;
    }

    // Backend API'den seferleri çekmeyi dener, başarısız olursa local mock veriyi kullanır
    public async Task<List<Trip>> GetTripsAsync()
    {
        try
        {
            // Backend API client'ını oluştur
            var client = _clientFactory.CreateClient("BackendApi");
            var trips = await client.GetFromJsonAsync<List<Trip>>("api/trips");
            return trips ?? new List<Trip>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Backend API erişim hatası: {ex.Message}. Local mock veri kullanılıyor.");
            
            try 
            {
                // Fallback: Local JSON dosyasından oku
                var trips = await _localClient.GetFromJsonAsync<List<Trip>>("data/trips.json");
                return trips ?? new List<Trip>();
            }
            catch (Exception localEx)
            {
                 Console.WriteLine($"Local veri okuma hatası: {localEx.Message}");
                 return new List<Trip>();
            }
        }
    }
}

