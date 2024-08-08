using Shared.Infrastructure.Services;

namespace Onboarding.Infrastructure;

public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        _ = services.AddScoped<ITokenClaimsService, OnboardingTokenClaimService>();
        _ = services.AddScoped<IRepository<UserRegistration>, UserRegistrationRepository>();
    }
}
