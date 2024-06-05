namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations;
public class OTPConfiguration : IEntityTypeConfiguration<OTP>
{
    public void Configure(EntityTypeBuilder<OTP> builder)
    {
        builder.ToTable("otps", Schemas.Onboarding);
    }
}
