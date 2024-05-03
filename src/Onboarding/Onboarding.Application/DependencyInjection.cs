using System.Reflection;
using Common.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Onboarding.Application;
public static  class DependencyInjection
{

    public static void AddOnboarding(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
            //cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

    }
}
