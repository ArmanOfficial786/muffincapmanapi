using Onboarding.Domain.Entities.InstitutionEntities;

namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration.InstitutionConfigurations;
public class InstitutionDocumentConfiguration : IEntityTypeConfiguration<DirtyInstitutionDocument>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionDocument> builder)
    {
        builder.ToTable("dirtyInstitutionDocument", Schemas.Onboarding);
    }
}
