using System.Text.Json.Serialization;
using Api.Client.Configuration;
using Common.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using MutualFund.Application;
using Onboarding.Application;
using Onboarding.Infrastructure;
using Onboarding.Infrastructure.Services;
using OpenEnd.Application;
using Shared.Application;
using Shared.Application.Configuration;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Services;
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

        _ = builder.Services.Configure<AppConfig>(builder.Configuration.GetSection("AppConfig"));
        _ = builder.Services.Configure<MailConfig>(builder.Configuration.GetSection("SMTPConfig"));

        var WebURL = builder.Configuration["AppConfig:WebURL"] ?? "";
        var CORSAllow = builder.Configuration["AppConfig:CORSAllow"] ?? "";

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
        _ = builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddSharedApplicationService();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddCommonApplicationService();
        builder.Services.AddOnboardingApplication();
        builder.Services.AddOnboardingInfrastructure();
        builder.Services.AddMutualFund();
        builder.Services.AddOpenEndSIP();
        builder.Services.AddWorkFlowApplication();
        _ = builder.Services.AddWorkflowInfrastructure();

        _ = builder.Services.AddTransient<TokenClaimServiceResolver>(serviceProvider => key =>
        {
            return key switch
            {
                "onboarding" => serviceProvider.GetService<OnboardingTokenClaimService>()!,
                _ => serviceProvider.GetService<IdentityTokenClaimService>()!,
            };
        });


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
