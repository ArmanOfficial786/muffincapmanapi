using Microsoft.Extensions.DependencyInjection;
using Onboarding.Infrastructure.Services;
using Security.Application.Interfaces;

namespace OpenEnd.Infrastructure;

public static class DependencyInjection
{
    public static void AddOpenEndInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
    }
}
