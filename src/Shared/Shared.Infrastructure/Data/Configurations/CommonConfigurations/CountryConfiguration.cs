using Shared.Domain.Entities.CommonEntities;

namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations;
internal class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries", Schemas.Common);
        builder.HasKey(x => x.Id)
            .HasName("PK_Country");
    }
}
