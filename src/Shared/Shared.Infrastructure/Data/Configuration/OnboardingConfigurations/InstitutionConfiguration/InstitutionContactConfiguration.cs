namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionContactConfiguration : IEntityTypeConfiguration<DirtyInstitutionContact>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContact> builder)
    {
        builder.ToTable("institution_contacts", Schemas.Onboarding);
    }
}
