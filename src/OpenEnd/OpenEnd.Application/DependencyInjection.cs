using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Onboarding.Infrastructure.Services;
using Security.Application.Interfaces;

namespace OpenEnd.Application;
public static class DependencyInjection
{
    public static void AddOpenEndSIP(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });
        services.AddScoped<IAuthService, AuthService>();
    }
}
