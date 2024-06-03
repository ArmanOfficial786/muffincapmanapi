namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations;
public class UserRegistrationConfiguration : IEntityTypeConfiguration<UserRegistration>
{
    public void Configure(EntityTypeBuilder<UserRegistration> builder)
    {
        builder.ToTable("user_registrations", Schemas.Onboarding);
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Scheme)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
