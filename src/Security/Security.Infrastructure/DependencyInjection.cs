using Microsoft.Extensions.DependencyInjection;
using Security.Application.Interfaces;
using Security.Infrastructure.Services;

namespace Security.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddSecurityInfrastructure(this IServiceCollection services)
    {
        _ = services.AddScoped<IAuthService, AuthService>();
        _ = services.AddScoped<ICryptoService, CryptoService>();

        return services;
    }
}
