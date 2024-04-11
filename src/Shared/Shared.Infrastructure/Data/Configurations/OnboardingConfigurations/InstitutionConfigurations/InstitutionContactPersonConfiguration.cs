namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionContactPersonConfiguration : IEntityTypeConfiguration<DirtyInstitutionContactPerson>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionContactPerson> builder)
    {
        builder.ToTable("institution_contact_person", Schemas.Onboarding);
    }
}
