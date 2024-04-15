using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonRelativeConfiguration : IEntityTypeConfiguration<DirtyPersonRelative>
{
    public void Configure(EntityTypeBuilder<DirtyPersonRelative> builder)
    {
        builder.ToTable("person_relatives", Schemas.Onboarding);
        builder.HasKey(x => x.PersonId);
    }
}
