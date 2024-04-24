using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Security.Application.Interfaces;
using Security.Application.Services;
using FluentValidation;
using Security.Application.Common.Behaviors;

namespace Security.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddSecurity(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
