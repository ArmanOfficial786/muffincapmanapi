using Microsoft.Extensions.DependencyInjection;
using Security.Application.Interfaces;
using Security.Domain.Entities;
using Security.Infrastructure.Repositories;
using Security.Infrastructure.Services;
using Shared.Application.Interfaces;

namespace Security.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddSecurityInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IRepository<Menu>, MenuRepository>();

        return services;
    }
}
