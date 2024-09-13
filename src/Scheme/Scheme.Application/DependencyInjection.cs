using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace MutualFund.Application;
public static class DependencyInjection
{
    public static void AddMutualFundApplication(this IServiceCollection services)
    {
        _ = services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());
        _ = services.AddMediatR(cfg =>
        {
            _ = cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });
    }
}
