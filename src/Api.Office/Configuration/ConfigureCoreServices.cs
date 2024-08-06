using Api.Office.Utils;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Repositories;

namespace Api.Office.Configuration;

public static class ConfigureCoreServices
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        _ = services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

        _ = services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
