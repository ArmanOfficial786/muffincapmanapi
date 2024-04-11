namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionConfiguration : IEntityTypeConfiguration<DirtyInstitution>
{

    public void Configure(EntityTypeBuilder<DirtyInstitution> builder)
    {
        builder.ToTable("institutions", Schemas.Onboarding);
    }
}
