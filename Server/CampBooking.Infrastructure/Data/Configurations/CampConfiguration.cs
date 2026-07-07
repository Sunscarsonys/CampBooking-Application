using CampBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampBooking.Infrastructure.Data.Configurations;

public class CampConfiguration : IEntityTypeConfiguration<Camp>
{
    public void Configure(EntityTypeBuilder<Camp> builder)
    {
        builder.ToTable("Camps");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Description)
               .IsRequired()
               .HasMaxLength(1000);

        builder.Property(c => c.Location)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(c => c.PricePerNight)
               .HasPrecision(10, 2);

        builder.Property(c => c.ImageUrl)
               .IsRequired();
    }
}