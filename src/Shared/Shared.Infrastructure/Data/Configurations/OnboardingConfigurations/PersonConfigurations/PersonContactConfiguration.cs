namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations.PersonConfigurations;
internal class PersonContactConfiguration : IEntityTypeConfiguration<DirtyPersonContact>
{
    public void Configure(EntityTypeBuilder<DirtyPersonContact> builder)
    {
        builder.ToTable("person_contacts", Schemas.Onboarding);      

    }
}
