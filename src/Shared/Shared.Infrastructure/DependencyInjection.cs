using System.Reflection;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Data.Interceptors;
using Shared.Infrastructure.Repositories;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        services.AddDbContext<MuffinsCapmanDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(configuration.GetConnectionString("DBConnection"));
        });

        services.AddIdentity<User, Role>()
            .AddEntityFrameworkStores<MuffinsCapmanDbContext>()
            .AddDefaultTokenProviders();

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = configuration["AppConfig:ApiURL"],
            ValidAudience = configuration["AppConfig:WebURL"],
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
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddTransient<IEmailService, EmailService>();
        services.AddTransient<IHashService, HashService>();

        services.AddScoped(typeof(IUnitOfWork), u =>
        {
            var context = u.GetService<MuffinsCapmanDbContext>();
            var mapper = u.GetService<IMapper>();
            if (context != null && mapper != null)
                return new UnitOfWork(context, mapper, u);
            else
                throw new Exception("DbContext or Mapper not injected");
        });
    }
}
