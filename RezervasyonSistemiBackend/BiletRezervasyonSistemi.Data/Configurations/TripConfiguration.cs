using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BiletRezervasyonSistemi.Data.Entities;

namespace BiletRezervasyonSistemi.Data.Configurations;

/// <summary>
/// Trip entity configuration
/// </summary>
public class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("Trips");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Firma)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.KalkisSehri)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.VarisSehri)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(t => t.KalkisZamani)
            .IsRequired();

        builder.Property(t => t.Fiyat)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(t => t.OtobusTipi)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(t => t.KoltukSayisi)
            .IsRequired();

        builder.Property(t => t.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        // Relationships
        builder.HasMany(t => t.Reservations)
            .WithOne(r => r.Trip)
            .HasForeignKey(r => r.TripId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
