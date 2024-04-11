namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionConfiguration : IEntityTypeConfiguration<DirtyInstitution>
{

    public void Configure(EntityTypeBuilder<DirtyInstitution> builder)
    {
        builder.ToTable("institutions", Schemas.Onboarding);
    }
}
