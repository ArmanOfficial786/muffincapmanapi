namespace Shared.Infrastructure;

public static class Configuration
{
    public static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
    {
        services.AddDbContext<ProductTrackingDbContext>(c =>
            c.UseSqlServer(configuration.GetConnectionString("DBConnection")));

        services.AddIdentity<User, Role>()
                   .AddEntityFrameworkStores<ProductTrackingDbContext>()
                                   .AddDefaultTokenProviders();

        //AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();

        services.AddScoped(typeof(IUnitOfWork), u =>
        {
            var context = u.GetService<ProductTrackingDbContext>();
            return new UnitOfWork(context);
        });
    }
}
