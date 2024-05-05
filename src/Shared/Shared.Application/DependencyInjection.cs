using System.Reflection;
namespace Shared.Application;
public static class DependencyInjection
{
    public static void AddSharedApplicationService(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
       
    }
}
