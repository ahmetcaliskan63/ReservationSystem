using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BiletRezervasyonSistemi.Data.Entities;

namespace BiletRezervasyonSistemi.Data.Configurations;

/// <summary>
/// Passenger entity configuration
/// </summary>
public class PassengerConfiguration : IEntityTypeConfiguration<Passenger>
{
    public void Configure(EntityTypeBuilder<Passenger> builder)
    {
        builder.ToTable("Passengers");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Ad)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Soyad)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Eposta)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.TCKimlikNo)
            .IsRequired()
            .HasMaxLength(11)
            .IsFixedLength();

        builder.Property(p => p.Telefon)
            .IsRequired()
            .HasMaxLength(11);

        builder.Property(p => p.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        // Relationships
        builder.HasMany(p => p.ReservationSeats)
            .WithOne(rs => rs.Passenger)
            .HasForeignKey(rs => rs.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
