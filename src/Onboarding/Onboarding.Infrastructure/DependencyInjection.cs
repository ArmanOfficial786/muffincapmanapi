namespace Onboarding.Infrastructure;

public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        _ = services.AddTransient<OnboardingTokenClaimService>();
        _ = services.AddScoped<IRepository<UserRegistration>, UserRegistrationRepository>();
    }
}
