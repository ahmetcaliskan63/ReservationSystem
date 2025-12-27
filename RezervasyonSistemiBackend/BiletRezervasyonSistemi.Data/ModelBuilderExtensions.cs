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
            new Trip { Id = 10, Firma = "Kamil Koç", KalkisSehri = "Antalya", VarisSehri = "İzmir", KalkisZamani = new DateTime(2025, 11, 5, 11, 0, 0), Fiyat = 450, OtobusTipi = "2+1", KoltukSayisi = 36, CreatedDate = DateTime.Now }
        );
    }
}
