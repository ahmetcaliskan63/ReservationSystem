using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BiletRezervasyonSistemi.Data.Entities;

namespace BiletRezervasyonSistemi.Data.Configurations;

/// <summary>
/// ReservationSeat entity configuration (Junction Table)
/// </summary>
public class ReservationSeatConfiguration : IEntityTypeConfiguration<ReservationSeat>
{
    public void Configure(EntityTypeBuilder<ReservationSeat> builder)
    {
        builder.ToTable("ReservationSeats");

        builder.HasKey(rs => rs.Id);

        builder.Property(rs => rs.SeatNumber)
            .IsRequired();

        builder.Property(rs => rs.CreatedDate)
            .IsRequired()
            .HasDefaultValueSql("GETDATE()");

        // Composite Index - Bir rezervasyonda aynı koltuk numarası tekrar edemez
        builder.HasIndex(rs => new { rs.ReservationId, rs.SeatNumber })
            .IsUnique();

        // Relationships
        builder.HasOne(rs => rs.Reservation)
            .WithMany(r => r.ReservationSeats)
            .HasForeignKey(rs => rs.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(rs => rs.Passenger)
            .WithMany(p => p.ReservationSeats)
            .HasForeignKey(rs => rs.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
