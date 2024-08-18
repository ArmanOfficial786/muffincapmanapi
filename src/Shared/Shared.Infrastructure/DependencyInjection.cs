using System.Reflection;
using System.Text;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Data.Interceptors;
using Shared.Infrastructure.Repositories;
using Shared.Infrastructure.Services;

namespace Shared.Infrastructure;

public static class DependencyInjection
{
    public static void AddSharedInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        _ = services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        _ = services.AddDbContext<MuffinsCapmanDbContext>((sp, options) =>
        {
            _ = options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            _ = options.UseSqlServer(configuration.GetConnectionString("DBConnection"));
        });

        _ = services.AddIdentity<User, Role>()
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

        _ = services.AddAuthentication(x =>
        {
            x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = tokenValidationParameters;
        });

        _ = services.AddScoped<ITokenClaimsService, IdentityTokenClaimService>();
        _ = services.AddAutoMapper(Assembly.GetExecutingAssembly());
        _ = services.AddTransient<IEmailService, EmailService>();
        _ = services.AddTransient<IHashService, HashService>();
        _ = services.AddTransient<IFileService, LocalStorageFileService>();

        _ = services.AddScoped(typeof(IUnitOfWork), u =>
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
