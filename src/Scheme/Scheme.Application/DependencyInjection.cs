using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace MutualFund.Application;
public static class DependencyInjection
{
    public static void AddMutualFund(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });
    }
}
