using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonConfiguration : IEntityTypeConfiguration<DirtyPerson>
{
    public void Configure(EntityTypeBuilder<DirtyPerson> builder)
    {
        builder.ToTable("persons", Schemas.Onboarding);
    }
}
