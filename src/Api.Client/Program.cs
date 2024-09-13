using System.Text.Json.Serialization;
using Api.Client.Configuration;
using Common.Application;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using MutualFund.Application;
using Onboarding.Application;
using Onboarding.Infrastructure;
using OpenEnd.Application;
using OpenEnd.Infrastructure;
using Payment.Application;
using Security.Application;
using Security.Infrastructure;
using Serilog;
using Shared.Application;
using Shared.Application.Configuration;
using Shared.Infrastructure.Data;
using Workflow.Application;
using Workflow.Infrastructure;

namespace Api.Client;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        if (builder.Configuration["Sentry:DSN"] != null)
            _ = builder.WebHost.UseSentry();

        var WebURL = builder.Configuration["AppConfig:WebURL"] ?? "";
        var CORSAllow = builder.Configuration["AppConfig:CORSAllow"] ?? "";

        builder.Services.AddSerilog((services, lc) => lc
            .MinimumLevel.Information()
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.File(
               System.IO.Path.Combine("C:", "LogFiles", "Application", "diagnostics.txt"),
               rollingInterval: RollingInterval.Day,
               fileSizeLimitBytes: 10 * 1024 * 1024,
               retainedFileCountLimit: 2,
               rollOnFileSizeLimit: true,
               shared: true,
               flushToDiskInterval: TimeSpan.FromSeconds(1)));

        _ = builder.Services.AddCors(options =>
        {
            options.AddPolicy(name: "AllowMuffinsCapmanWeb",
                  policy =>
                  {
                      _ = policy
                      .WithOrigins(CORSAllow)
                      .WithHeaders("Authorization", "Content-Type")
                      .AllowAnyMethod();
                  });
        });

        _ = builder.Services.AddControllers().AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        _ = builder.Services.AddEndpointsApiExplorer();

        _ = builder.Services.AddSwaggerGen(options =>
            options.MapType<DateOnly>(() => new OpenApiSchema
            {
                Type = "string",
                Format = "date",
                Example = new OpenApiString("2024-01-01")
            })
        );

        /* Onboarding infrastructure (AddOnboardingInfrastructure) must be injected below 
         * Shared infrastructure (AddInfrastructure) as JWT service implementation for CLIENT
         * is injected in Onboarding infrastructure
         */
        _ = builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddSharedApplication(builder.Configuration);
        builder.Services.AddSharedInfrastructure(builder.Configuration);
        builder.Services.AddCommonApplication();
        builder.Services.AddOnboardingApplication();
        builder.Services.AddOnboardingInfrastructure();
        builder.Services.AddMutualFundApplication();
        builder.Services.AddOpenEndApplication();
        builder.Services.AddWorkFlowApplication();
        _ = builder.Services.AddWorkflowInfrastructure();
        builder.Services.AddSecurityInfrastructure();
        builder.Services.AddOpenEndInfrastructure();
        builder.Services.AddPaymentApplication(builder.Configuration);

        builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromMinutes(double.Parse(builder.Configuration["AppConfig:PasswordResetTokenLifeTime:Minute"]!))
        );

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            _ = app.UseSwagger();
            _ = app.UseSwaggerUI();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MuffinsCapmanDbContext>();
                db.Database.Migrate();
            }
        }

        _ = app.UseHttpsRedirection();

        _ = app.UseExceptionHandler(options => { });
        _ = app.UseCors("AllowMuffinsCapmanWeb");
        _ = app.UseAuthentication();
        _ = app.UseAuthorization();

        _ = app.MapControllers();

        app.Run();
    }
}
