using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonDocumentConfiguration : IEntityTypeConfiguration<DirtyPersonDocument>
{
    public void Configure(EntityTypeBuilder<DirtyPersonDocument> builder)
    {
        builder.ToTable("person_documents", Schemas.Onboarding);
        builder.HasOne(x=>x.DocumentType)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
