namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionContactConfiguration : IEntityTypeConfiguration<DirtyInstitutionContact>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContact> builder)
    {
        _ = builder.ToTable("institution_contacts", Schemas.Onboarding);
    }
}
