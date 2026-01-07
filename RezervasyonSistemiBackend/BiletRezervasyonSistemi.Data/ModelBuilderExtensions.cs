using Microsoft.EntityFrameworkCore;
using BiletRezervasyonSistemi.Data.Entities;

namespace BiletRezervasyonSistemi.Data;

/// <summary>
/// Seed data için extension metodlar
/// </summary>
public static class ModelBuilderExtensions
{
    public static void SeedData(this ModelBuilder modelBuilder)
    {
        // Trip seed data - trips.json'dan alınan veriler
        modelBuilder.Entity<Trip>().HasData(
            new Trip { Id = 1, Firma = "Kamil Koç", KalkisSehri = "İstanbul", VarisSehri = "Ankara", KalkisZamani = new DateTime(2025, 11, 5, 8, 0, 0), Fiyat = 450, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 2, Firma = "Metro Turizm", KalkisSehri = "İzmir", VarisSehri = "Bursa", KalkisZamani = new DateTime(2025, 11, 5, 14, 30, 0), Fiyat = 380, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 3, Firma = "Pamukkale Turizm", KalkisSehri = "Ankara", VarisSehri = "Antalya", KalkisZamani = new DateTime(2025, 11, 5, 22, 0, 0), Fiyat = 520, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 4, Firma = "Lüks Artvin", KalkisSehri = "Trabzon", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2025, 11, 5, 20, 0, 0), Fiyat = 580, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 5, Firma = "Nilüfer Turizm", KalkisSehri = "Bursa", VarisSehri = "İzmir", KalkisZamani = new DateTime(2025, 11, 5, 10, 0, 0), Fiyat = 320, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 6, Firma = "Varan Turizm", KalkisSehri = "İstanbul", VarisSehri = "Konya", KalkisZamani = new DateTime(2025, 11, 5, 16, 0, 0), Fiyat = 480, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 7, Firma = "Alpar Turizm", KalkisSehri = "Ankara", VarisSehri = "İzmir", KalkisZamani = new DateTime(2025, 11, 5, 12, 0, 0), Fiyat = 420, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 8, Firma = "Ben Turizm", KalkisSehri = "Adana", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2025, 11, 5, 18, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 9, Firma = "Özkaymak Turizm", KalkisSehri = "Samsun", VarisSehri = "Ankara", KalkisZamani = new DateTime(2025, 11, 5, 9, 0, 0), Fiyat = 380, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 10, Firma = "Kamil Koç", KalkisSehri = "Antalya", VarisSehri = "İzmir", KalkisZamani = new DateTime(2025, 11, 5, 11, 0, 0), Fiyat = 450, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            
            // 7 Ocak 2026 Seferleri
            new Trip { Id = 11, Firma = "Kamil Koç", KalkisSehri = "İstanbul", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 7, 8, 0, 0), Fiyat = 450, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 12, Firma = "Metro Turizm", KalkisSehri = "İstanbul", VarisSehri = "İzmir", KalkisZamani = new DateTime(2026, 1, 7, 9, 30, 0), Fiyat = 420, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 13, Firma = "Pamukkale Turizm", KalkisSehri = "Ankara", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 7, 10, 0, 0), Fiyat = 520, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 14, Firma = "Varan Turizm", KalkisSehri = "İstanbul", VarisSehri = "Bursa", KalkisZamani = new DateTime(2026, 1, 7, 11, 0, 0), Fiyat = 280, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 15, Firma = "Lüks Artvin", KalkisSehri = "İzmir", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 7, 13, 0, 0), Fiyat = 410, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 16, Firma = "Nilüfer Turizm", KalkisSehri = "Bursa", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 7, 15, 30, 0), Fiyat = 480, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 17, Firma = "Alpar Turizm", KalkisSehri = "Ankara", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 7, 17, 0, 0), Fiyat = 450, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 18, Firma = "Ben Turizm", KalkisSehri = "Adana", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 7, 19, 0, 0), Fiyat = 380, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 19, Firma = "Özkaymak Turizm", KalkisSehri = "Trabzon", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 7, 20, 30, 0), Fiyat = 580, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 20, Firma = "Metro Turizm", KalkisSehri = "Antalya", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 7, 22, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            
            // 8 Ocak 2026 Seferleri
            new Trip { Id = 21, Firma = "Kamil Koç", KalkisSehri = "İstanbul", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 8, 7, 30, 0), Fiyat = 450, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 22, Firma = "Pamukkale Turizm", KalkisSehri = "İzmir", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 8, 9, 0, 0), Fiyat = 420, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 23, Firma = "Varan Turizm", KalkisSehri = "Ankara", VarisSehri = "İzmir", KalkisZamani = new DateTime(2026, 1, 8, 10, 30, 0), Fiyat = 420, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 24, Firma = "Metro Turizm", KalkisSehri = "Bursa", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 8, 12, 0, 0), Fiyat = 280, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 25, Firma = "Lüks Artvin", KalkisSehri = "İstanbul", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 8, 14, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 26, Firma = "Nilüfer Turizm", KalkisSehri = "Samsun", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 8, 16, 0, 0), Fiyat = 380, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 27, Firma = "Alpar Turizm", KalkisSehri = "Konya", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 8, 18, 0, 0), Fiyat = 480, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 28, Firma = "Ben Turizm", KalkisSehri = "Ankara", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 8, 19, 30, 0), Fiyat = 520, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 29, Firma = "Özkaymak Turizm", KalkisSehri = "İzmir", VarisSehri = "Bursa", KalkisZamani = new DateTime(2026, 1, 8, 21, 0, 0), Fiyat = 320, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 30, Firma = "Kamil Koç", KalkisSehri = "Adana", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 8, 23, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            
            // 9 Ocak 2026 Seferleri
            new Trip { Id = 31, Firma = "Metro Turizm", KalkisSehri = "İstanbul", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 9, 8, 0, 0), Fiyat = 450, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 32, Firma = "Pamukkale Turizm", KalkisSehri = "İstanbul", VarisSehri = "İzmir", KalkisZamani = new DateTime(2026, 1, 9, 9, 30, 0), Fiyat = 420, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 33, Firma = "Varan Turizm", KalkisSehri = "Ankara", VarisSehri = "Bursa", KalkisZamani = new DateTime(2026, 1, 9, 11, 0, 0), Fiyat = 350, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 34, Firma = "Kamil Koç", KalkisSehri = "İzmir", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 9, 13, 0, 0), Fiyat = 480, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 35, Firma = "Lüks Artvin", KalkisSehri = "Bursa", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 9, 15, 0, 0), Fiyat = 350, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 36, Firma = "Nilüfer Turizm", KalkisSehri = "Antalya", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 9, 17, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 37, Firma = "Alpar Turizm", KalkisSehri = "İstanbul", VarisSehri = "Trabzon", KalkisZamani = new DateTime(2026, 1, 9, 19, 0, 0), Fiyat = 580, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 38, Firma = "Ben Turizm", KalkisSehri = "Ankara", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 9, 20, 30, 0), Fiyat = 450, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 39, Firma = "Özkaymak Turizm", KalkisSehri = "Konya", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 9, 22, 0, 0), Fiyat = 380, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 40, Firma = "Metro Turizm", KalkisSehri = "Samsun", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 9, 23, 30, 0), Fiyat = 520, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            
            // 10 Ocak 2026 Seferleri
            new Trip { Id = 41, Firma = "Kamil Koç", KalkisSehri = "İstanbul", VarisSehri = "İzmir", KalkisZamani = new DateTime(2026, 1, 10, 7, 0, 0), Fiyat = 420, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 42, Firma = "Pamukkale Turizm", KalkisSehri = "Ankara", VarisSehri = "İstanbul", KalkisZamani = new DateTime(2026, 1, 10, 8, 30, 0), Fiyat = 450, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 43, Firma = "Varan Turizm", KalkisSehri = "İzmir", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 10, 10, 0, 0), Fiyat = 410, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 44, Firma = "Metro Turizm", KalkisSehri = "Bursa", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 10, 12, 0, 0), Fiyat = 480, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 45, Firma = "Lüks Artvin", KalkisSehri = "Antalya", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 10, 14, 0, 0), Fiyat = 520, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 46, Firma = "Nilüfer Turizm", KalkisSehri = "İstanbul", VarisSehri = "Bursa", KalkisZamani = new DateTime(2026, 1, 10, 16, 0, 0), Fiyat = 280, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 47, Firma = "Alpar Turizm", KalkisSehri = "Trabzon", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 10, 18, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 48, Firma = "Ben Turizm", KalkisSehri = "İstanbul", VarisSehri = "Antalya", KalkisZamani = new DateTime(2026, 1, 10, 20, 0, 0), Fiyat = 550, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now },
            new Trip { Id = 49, Firma = "Özkaymak Turizm", KalkisSehri = "Ankara", VarisSehri = "İzmir", KalkisZamani = new DateTime(2026, 1, 10, 21, 30, 0), Fiyat = 420, OtobusTipi = "2+2", KoltukSayisi = 40, CreatedDate = DateTime.Now },
            new Trip { Id = 50, Firma = "Kamil Koç", KalkisSehri = "Adana", VarisSehri = "Ankara", KalkisZamani = new DateTime(2026, 1, 10, 23, 0, 0), Fiyat = 380, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now }
        );
    }
}
