using Onboarding.Domain.Entities.PersonEntities;

namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonAddressConfiguration : IEntityTypeConfiguration<DirtyPersonAddress>
{
    public void Configure(EntityTypeBuilder<DirtyPersonAddress> builder)
    {
        builder.ToTable("person_addresses", Schemas.Onboarding);
    }
}
