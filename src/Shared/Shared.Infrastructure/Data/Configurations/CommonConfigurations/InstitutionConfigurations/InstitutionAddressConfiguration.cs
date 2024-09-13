namespace Shared.Infrastructure.Data.Configurations.CommonConfigurations.InstitutionConfigurations;
public class InstitutionAddressConfiguration : IEntityTypeConfiguration<InstitutionAddress>
{
    public void Configure(EntityTypeBuilder<InstitutionAddress> builder)
    {
        _ = builder.ToTable("institution_addresses", Schemas.Common);
    }
}
