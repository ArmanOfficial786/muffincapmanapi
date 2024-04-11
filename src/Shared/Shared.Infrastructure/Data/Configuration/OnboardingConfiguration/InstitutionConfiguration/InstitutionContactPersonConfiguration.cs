namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionContactPersonConfiguration : IEntityTypeConfiguration<DirtyInstitutionContactPerson>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContactPerson> builder)
    {
        builder.ToTable("institution_contact_person", Schemas.Onboarding);
    }
}
