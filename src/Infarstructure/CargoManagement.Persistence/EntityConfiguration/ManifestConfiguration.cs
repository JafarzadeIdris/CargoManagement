using CargoManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoManagement.Persistence.EntityConfiguration
{
    public class ManifestConfiguration : IEntityTypeConfiguration<ManifestEntity>
    {
        public void Configure(EntityTypeBuilder<ManifestEntity> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.ManifestNumber)
                .IsRequired()
                .HasMaxLength(50);
            builder.HasIndex(x => x.ManifestNumber)
                 .IsUnique();

            builder.Property(x => x.FlightNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.DepartureAirport)
                .IsRequired()
                .HasMaxLength(3)
                .IsFixedLength();

            builder.Property(x => x.ArrivalAirport)
                .IsRequired()
                .HasMaxLength(3)
                .IsFixedLength();

            builder.Property(x => x.DepartureDate)
                .IsRequired();

            builder.Property(x => x.TotalWeight)
                .IsRequired()
                .HasPrecision(18, 2); 

            
            builder.HasMany(x => x.Packages)
                   .WithOne(x => x.Manifest)
                   .HasForeignKey(x => x.ManifestId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
