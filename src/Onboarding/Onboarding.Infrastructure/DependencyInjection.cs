using Microsoft.Extensions.DependencyInjection;
using Onboarding.Infrastructure.Services;
using Shared.Application.Interfaces;

namespace Onboarding.Infrastructure;

public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        services.AddTransient<OnboardingTokenClaimService>();
    }
}
