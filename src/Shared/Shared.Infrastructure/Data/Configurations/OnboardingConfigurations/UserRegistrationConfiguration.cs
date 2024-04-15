namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations;
public class UserRegistrationConfiguration : IEntityTypeConfiguration<UserRegistration>
{
    public void Configure(EntityTypeBuilder<UserRegistration> builder)
    {
        builder.ToTable("user_registrations", Schemas.Onboarding);
        builder.HasKey(x => new { x.PersonId, x.InstitutionId });
        builder.HasIndex(x => x.Boid)
            .IsUnique();
    }
}
