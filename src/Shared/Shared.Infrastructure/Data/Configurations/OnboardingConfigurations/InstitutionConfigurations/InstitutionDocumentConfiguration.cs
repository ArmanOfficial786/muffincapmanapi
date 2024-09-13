namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.InstitutionConfigurations;
public class InstitutionDocumentConfiguration : IEntityTypeConfiguration<DirtyInstitutionDocument>
{
    public void Configure(EntityTypeBuilder<DirtyInstitutionDocument> builder)
    {
        _ = builder.ToTable("institution_documents", Schemas.Onboarding);
        _ = builder.HasOne(x => x.DocumentType)
           .WithMany()
           .OnDelete(DeleteBehavior.Restrict);
    }
}
