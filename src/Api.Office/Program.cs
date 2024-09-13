using System.Text.Json.Serialization;
using Api.Office.Configuration;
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
using Security.Application;
using Security.Infrastructure;
using Shared.Application;
using Shared.Application.Configuration;
using Shared.Infrastructure;
using Shared.Infrastructure.Data;
using Workflow.Application;
using Workflow.Infrastructure;
namespace Api.Office;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        if (builder.Configuration["Sentry:DSN"] != null)
            _ = builder.WebHost.UseSentry();

        _ = builder.Services.Configure<MailConfig>(builder.Configuration.GetSection("SMTPConfig"));
        _ = builder.Services.Configure<AppConfig>(builder.Configuration.GetSection("AppConfig"));

        var WebURL = builder.Configuration["AppConfig:WebURL"] ?? "";
        var CORSAllow = builder.Configuration["AppConfig:CORSAllow"] ?? "";

        _ = builder.Services.AddCors(options =>
        {
            options.AddPolicy(name: "AllowMuffinsCapmanWeb",
                  policy =>
                  {
                      _ = policy
                      .WithOrigins(CORSAllow.Split(";"))
                      .WithHeaders("Authorization", "Content-Type")
                      .AllowAnyMethod();
                  });
        });

        _ = builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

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

        /* Shared infrastructure (AddInfrastructure) must be injected below 
         * Onboarding infrastructure (AddOnboardingInfrastructure) as 
         * JWT service implementation for OFFICE is injected in Shared infrastructure
         */
        builder.Services.AddOnboardingInfrastructure();
        _ = builder.Services.AddSecurityApplication();
        _ = builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddSharedInfrastructure(builder.Configuration);
        builder.Services.AddOnboardingApplication();
        builder.Services.AddSharedApplication(builder.Configuration);
        builder.Services.AddMutualFundApplication();
        builder.Services.AddCommonApplication();
        builder.Services.AddWorkFlowApplication();
        builder.Services.AddOpenEndApplication();
        _ = builder.Services.AddWorkflowInfrastructure();
        builder.Services.AddOpenEndInfrastructure();
        _ = builder.Services.AddSecurityInfrastructure();

        builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromMinutes(double.Parse(builder.Configuration["AppConfig:PasswordResetTokenLifeTime:Minute"]!))
        );

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            _ = app.UseSwagger();
            _ = app.UseSwaggerUI();
        }

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<MuffinsCapmanDbContext>();
            db.Database.Migrate();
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
