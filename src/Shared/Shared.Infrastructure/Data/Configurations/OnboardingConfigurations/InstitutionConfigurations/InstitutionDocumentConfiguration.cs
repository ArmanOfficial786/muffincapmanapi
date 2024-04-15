namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionDocumentConfiguration : IEntityTypeConfiguration<DirtyInstitutionDocument>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionDocument> builder)
    {
        builder.ToTable("institution_documents", Schemas.Onboarding);
        builder.HasKey(x => x.InstitutionId);
    }
}
