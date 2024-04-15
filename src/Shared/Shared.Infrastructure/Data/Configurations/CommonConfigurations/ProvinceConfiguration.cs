using Shared.Domain.Entities.CommonEntities;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class ProvinceConfiguration : IEntityTypeConfiguration<Province>
{
    public void Configure(EntityTypeBuilder<Province> builder)
    {
        builder.ToTable("provinces", Schemas.Common);
    }
}
