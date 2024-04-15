using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonOccupationConfiguration : IEntityTypeConfiguration<DirtyPersonOccupation>
{
    public void Configure(EntityTypeBuilder<DirtyPersonOccupation> builder)
    {
        builder.ToTable("person_occupations", Schemas.Onboarding);
        builder.HasKey(x => x.PersonId);
    }
}
