namespace OpenEnd.Application;
public static class DependencyInjection
{
    public static void AddOpenEndSIP(this IServiceCollection services)
    {
        _ = services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());
        _ = services.AddMediatR(cfg =>
        {
            _ = cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
        });
        _ = services.AddScoped<IAuthService, AuthService>();
    }
}
