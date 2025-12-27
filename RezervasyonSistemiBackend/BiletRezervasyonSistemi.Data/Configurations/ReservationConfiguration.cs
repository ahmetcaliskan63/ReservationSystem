using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BiletRezervasyonSistemi.Data.Entities;

namespace BiletRezervasyonSistemi.Data.Configurations;

/// <summary>
/// Reservation entity configuration
/// </summary>
public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("Reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ReservationCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.ReservationCode)
            .IsUnique();

        builder.Property(r => r.ReservationDate)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        builder.Property(r => r.TotalAmount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(r => r.Status)
            .IsRequired()
            .HasConversion<int>();

        // Relationships
        builder.HasOne(r => r.Trip)
            .WithMany(t => t.Reservations)
            .HasForeignKey(r => r.TripId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.ReservationSeats)
            .WithOne(rs => rs.Reservation)
            .HasForeignKey(rs => rs.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
