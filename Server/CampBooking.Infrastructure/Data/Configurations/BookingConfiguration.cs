using CampBooking.Domain.Entities;
using CampBooking.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampBooking.Infrastructure.Data.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        builder.HasIndex(b => b.BookingReference)
               .IsUnique();

        builder.Property(b => b.BookingReference)
               .HasMaxLength(8)
               .IsRequired();

        builder.Property(b => b.TotalAmount)
               .HasPrecision(10, 2);

        builder.Property(b => b.BillingAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(b => b.PhoneNumber)
               .HasMaxLength(15)
               .IsRequired();

        builder.Property(b => b.Status)
               .HasConversion<string>()
               .HasMaxLength(20)
               .IsRequired();

        builder.HasOne(b => b.Camp)
               .WithMany(c => c.Bookings)
               .HasForeignKey(b => b.CampId);

        builder.HasOne(b => b.User)
               .WithMany(u => u.Bookings)
               .HasForeignKey(b => b.UserId);
    }
}