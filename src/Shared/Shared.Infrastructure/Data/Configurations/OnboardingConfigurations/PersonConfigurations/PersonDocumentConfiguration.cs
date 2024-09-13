namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonDocumentConfiguration : IEntityTypeConfiguration<DirtyPersonDocument>
{
    public void Configure(EntityTypeBuilder<DirtyPersonDocument> builder)
    {
        _ = builder.ToTable("person_documents", Schemas.Onboarding);
        _ = builder.HasOne(x => x.DocumentType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
