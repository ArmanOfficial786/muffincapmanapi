using Shared.Infrastructure.Services;

namespace Onboarding.Infrastructure;

public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ITokenClaimsService, OnboardingTokenClaimService>();
        services.AddScoped<IRepository<UserRegistration>, UserRegistrationRepository>();
    }
}
