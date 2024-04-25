using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Repositories;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MuffinsCapmanDbContext>(c =>
            c.UseSqlServer(configuration.GetConnectionString("DBConnection")));

        services.AddIdentity<User, Role>()
            .AddEntityFrameworkStores<MuffinsCapmanDbContext>()
            .AddDefaultTokenProviders();

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["AppConfig:Issuer"],
            ValidAudience = configuration["AppConfig:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["AppConfig:ApiKey"]!))
        };
        //builder.Services.AddSingleton(tokenValidationParameters);

        services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = tokenValidationParameters;
        });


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
