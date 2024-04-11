namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionAddressConfiguration : IEntityTypeConfiguration<DirtyInstitutionAddress>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionAddress> builder)
    {
        builder.ToTable("institution_addresses", Schemas.Onboarding);
    }
}
