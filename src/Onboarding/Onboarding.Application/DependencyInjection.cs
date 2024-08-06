namespace Onboarding.Application;
public static class DependencyInjection
{

    public static void AddOnboardingApplication(this IServiceCollection services)
    {
        _ = services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());
        _ = services.AddMediatR(cfg =>
        {
            _ = cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
            _ = cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        _ = services.AddRazorPages();
        _ = services.AddControllersWithViews().AddRazorRuntimeCompilation();

    }
}
