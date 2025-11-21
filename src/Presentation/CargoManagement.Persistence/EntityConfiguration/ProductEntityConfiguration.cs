using CargoManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoManagement.Persistence.EntityConfiguration
{
    public class ProductEntityConfiguration : IEntityTypeConfiguration<PackageEntity>
    {
        public void Configure(EntityTypeBuilder<PackageEntity> builder)
        {
            builder.HasKey(x => x.Id);

            
        }
    }
}
