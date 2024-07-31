using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace OpenEnd.Application;
public static class DependencyInjection
{
    public static void AddOpenEndApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });
    }
}
