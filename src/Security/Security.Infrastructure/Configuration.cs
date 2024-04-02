using Microsoft.Extensions.Configuration;
using Security.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Security.Infrastructure;
public static class Configuration
{
    public static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
    {
        services.AddDbContext<MuffinsCapmanDbContext>(c =>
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
