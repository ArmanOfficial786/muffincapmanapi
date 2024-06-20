namespace Onboarding.Infrastructure;
public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRepository<UserRegistration>, UserRegistrationRepository>();
    }
}
