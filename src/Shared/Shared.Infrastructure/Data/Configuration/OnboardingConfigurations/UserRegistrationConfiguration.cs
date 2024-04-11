namespace Shared.Infrastructure.Data.Configuration.OnboardingConfiguration;
public class UserRegistrationConfiguration : IEntityTypeConfiguration<UserRegistration>
{
    public void Configure(EntityTypeBuilder<UserRegistration> builder)
    {
        builder.ToTable("user_registrations", Schemas.Onboarding);
    }
}
