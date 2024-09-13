using System.Reflection;
using Microsoft.Extensions.Configuration;
using Shared.Application.Configuration;
namespace Shared.Application;
public static class DependencyInjection
{
    public static void AddSharedApplication(this IServiceCollection services, IConfiguration configuration)
    {
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());

        _ = services.Configure<AppConfig>(configuration.GetSection("AppConfig"));
        _ = services.Configure<MailConfig>(configuration.GetSection("SMTPConfig"));
    }
}
