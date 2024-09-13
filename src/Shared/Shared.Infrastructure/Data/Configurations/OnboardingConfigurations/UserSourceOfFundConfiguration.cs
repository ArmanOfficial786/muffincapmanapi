namespace Shared.Infrastructure.Data.Configurations.OnboardingConfigurations;
public class UserSourceOfFundConfiguration : IEntityTypeConfiguration<UserSourceOfFund>
{
    public void Configure(EntityTypeBuilder<UserSourceOfFund> builder)
    {
        _ = builder.ToTable("source_of_funds", Schemas.Onboarding);
    }
}
