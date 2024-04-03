using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Repositories;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure;

public static class Configuration
{
    public static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
    {
        services.AddDbContext<MuffinsCapmanDbContext>(c =>
            c.UseSqlServer(configuration.GetConnectionString("DBConnection")));

        services.AddIdentity<User, Role>()
                   .AddEntityFrameworkStores<MuffinsCapmanDbContext>()
                                   .AddDefaultTokenProviders();

        //AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();

        services.AddScoped(typeof(IUnitOfWork), u =>
        {
            var context = u.GetService<MuffinsCapmanDbContext>();
            if (context != null)
                return new UnitOfWork(context);
            else
                throw new Exception("DbContext not injected");
        });
    }
}
