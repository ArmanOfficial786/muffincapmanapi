using Common.Domain.Entities.LookupEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionDesignationConfiguration : IEntityTypeConfiguration<InstitutionDesignation>
{
    public void Configure(EntityTypeBuilder<InstitutionDesignation> builder)
    {
        builder.ToTable("institution_designations", Schemas.Onboarding);
    }
}
