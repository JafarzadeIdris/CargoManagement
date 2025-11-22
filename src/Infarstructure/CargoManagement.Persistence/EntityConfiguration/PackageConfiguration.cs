using CargoManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoManagement.Persistence.EntityConfiguration
{
    public class PackageConfiguration : IEntityTypeConfiguration<PackageEntity>
    {
        public void Configure(EntityTypeBuilder<PackageEntity> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Weight)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(x => x.Length)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(x => x.Width)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(x => x.Height)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(x => x.SenderName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.ReceiverName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.ReceiverAddress)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.TrackingNumber)
                .IsRequired()
                .HasMaxLength(50);
            builder.HasIndex(x => x.TrackingNumber)
                .IsUnique();

            builder.HasOne(x => x.Manifest)
                   .WithMany(x => x.Packages)
                   .HasForeignKey(x => x.ManifestId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
