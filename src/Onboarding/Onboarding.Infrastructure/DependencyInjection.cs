using Microsoft.Extensions.DependencyInjection;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Repositories;
using Shared.Application.Interfaces;

namespace Onboarding.Infrastructure;
public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRepository<UserRegistration>, UserRegistrationRepository>();
    }
}
