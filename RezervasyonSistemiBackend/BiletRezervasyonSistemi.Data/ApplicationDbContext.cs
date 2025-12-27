using Microsoft.EntityFrameworkCore;
using BiletRezervasyonSistemi.Data.Entities;
using BiletRezervasyonSistemi.Data.Configurations;

namespace BiletRezervasyonSistemi.Data;

/// <summary>
/// Ana veritabanı context sınıfı
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSet'ler - Veritabanı tabloları
    public DbSet<Trip> Trips { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Passenger> Passengers { get; set; }
    public DbSet<ReservationSeat> ReservationSeats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Fluent API Configurations
        modelBuilder.ApplyConfiguration(new TripConfiguration());
        modelBuilder.ApplyConfiguration(new ReservationConfiguration());
        modelBuilder.ApplyConfiguration(new PassengerConfiguration());
        modelBuilder.ApplyConfiguration(new ReservationSeatConfiguration());
        
        // Seed Data
        modelBuilder.SeedData();
    }
}
