

namespace Shared.Infrastructure.Data.Configuration.CommonConfigurations;
internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries", Schemas.Common);
    }
}
