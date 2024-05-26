 using Api.Client.Utils;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Repositories;

namespace Api.Office.Configuration;

public static class ConfigureCoreServices
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
