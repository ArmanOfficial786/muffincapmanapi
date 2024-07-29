using Api.Office.Configuration;
using Common.Application;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Onboarding.Application;
using Onboarding.Infrastructure;
using Security.Application;
using MutualFund.Application;
using OpenEnd.Application;
using Security.Infrastructure;
using Shared.Application;
using Shared.Application.Configuration;
using Shared.Infrastructure;
using System.Text.Json.Serialization;
using Shared.Application.Interfaces;
using Onboarding.Infrastructure.Services;
using Shared.Infrastructure.Services;
using Workflow.Application;
using Shared.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Workflow.Infrastructure;
using Microsoft.AspNetCore.Identity;
namespace Api.Office;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.Configure<MailConfig>(builder.Configuration.GetSection("SMTPConfig"));
        builder.Services.Configure<AppConfig>(builder.Configuration.GetSection("AppConfig"));

        var WebURL = builder.Configuration["AppConfig:WebURL"] ?? "";
        var CORSAllow = builder.Configuration["AppConfig:CORSAllow"] ?? "";

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(name: "AllowMuffinsCapmanWeb",
                  policy =>
                  {
                      policy
                      .WithOrigins(CORSAllow)
                      .WithHeaders("Authorization", "Content-Type")
                      .AllowAnyMethod();
                  });
        });

        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
            options.MapType<DateOnly>(() => new OpenApiSchema
            {
                Type = "string",
                Format = "date",
                Example = new OpenApiString("2024-01-01")
            })
        );
        builder.Services.AddSecurityApplication();
        builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddOnboardingApplication();
        builder.Services.AddOnboardingInfrastructure();
        builder.Services.AddSharedApplicationService();
        builder.Services.AddMutualFund();
        builder.Services.AddCommonApplicationService();
        builder.Services.AddWorkFlowApplication();
        builder.Services.AddOpenEndSIP();
        builder.Services.AddSecurityInfrastructure();
        builder.Services.AddWorkflowInfrastructure();

        builder.Services.AddTransient<TokenClaimServiceResolver>(serviceProvider => key =>
        {
            return key switch
            {
                "onboarding" => serviceProvider.GetService<OnboardingTokenClaimService>()!,
                _ => serviceProvider.GetService<IdentityTokenClaimService>()!,
            };
        });
        builder.Services.Configure<DataProtectionTokenProviderOptions>(options => 
            options.TokenLifespan = TimeSpan.FromMinutes(30));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MuffinsCapmanDbContext>();
            db.Database.Migrate();
        }

        app.UseHttpsRedirection();

        app.UseExceptionHandler(options => { });
        app.UseCors("AllowMuffinsCapmanWeb");
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
