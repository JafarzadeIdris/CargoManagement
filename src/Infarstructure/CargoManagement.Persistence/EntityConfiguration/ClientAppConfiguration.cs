using CargoManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoManagement.Persistence.EntityConfiguration
{
    public class ClientAppConfiguration : IEntityTypeConfiguration<ClientAppEntity>
    {
        public void Configure(EntityTypeBuilder<ClientAppEntity> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.ClientId)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.ClientSecretHash)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(x => x.IsActive)
                .IsRequired();
        }
    }
}
