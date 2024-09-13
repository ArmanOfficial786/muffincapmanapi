namespace OpenEnd.Infrastructure;

public static class DependencyInjection
{
    public static void AddOpenEndInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ICustomerSIPService, CustomerSIPService>();
        services.AddScoped<IAuthService, AuthService>();
    }
}
