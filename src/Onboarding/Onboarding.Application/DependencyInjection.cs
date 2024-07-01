using Shared.Infrastructure.Services;

namespace Onboarding.Application;
public static class DependencyInjection
{

    public static void AddOnboardingApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));   
        });
        services.AddRazorPages();
        services.AddTransient<RazorMailToStringRenderer>();
        services.AddControllersWithViews().AddRazorRuntimeCompilation();

    }
}
