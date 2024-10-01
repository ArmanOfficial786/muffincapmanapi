using Microsoft.Extensions.DependencyInjection;
using Security.Application.Interfaces;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddTransient<ICryptoService, ICryptoService>();
        return services;
    }
}
