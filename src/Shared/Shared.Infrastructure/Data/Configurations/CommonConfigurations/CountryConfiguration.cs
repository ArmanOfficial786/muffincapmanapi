using Shared.Domain.Entities.AddressEntities;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries", Schemas.Common);
    }
}
