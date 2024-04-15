using Shared.Domain.Entities.CommonEntities;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class MunicipalityConfiguration : IEntityTypeConfiguration<Municipality>
{
    public void Configure(EntityTypeBuilder<Municipality> builder)
    {
        builder.ToTable("municipalities", Schemas.Common);
    }
}
