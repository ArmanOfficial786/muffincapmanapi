using Api.Office.Configuration;
using Common.Application;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Onboarding.Application;
using Onboarding.Infrastructure;
using Shared.Application;
using Shared.Application.Configuration;
using System.Text.Json.Serialization;
using MutualFund.Application;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Data;
using OpenEnd.Application;
using Workflow.Application;
using Workflow.Infrastructure;
using Microsoft.AspNetCore.Identity;
using OpenEnd.Infrastructure;

namespace Api.Client;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.Configure<AppConfig>(builder.Configuration.GetSection("AppConfig")); 
        builder.Services.Configure<MailConfig>(builder.Configuration.GetSection("SMTPConfig"));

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

        builder.Services.AddControllers().AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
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

        /* Onboarding infrastructure (AddOnboardingInfrastructure) must be injected below 
         * Shared infrastructure (AddInfrastructure) as JWT creating service implementation for CLIENT
         * is injected in Onboarding infrastructure
         */
        builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddSharedApplicationService();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddCommonApplicationService();
        builder.Services.AddOnboardingApplication();
        builder.Services.AddOnboardingInfrastructure();
        builder.Services.AddMutualFund();
        builder.Services.AddOpenEndApplication();
        builder.Services.AddWorkFlowApplication();
        builder.Services.AddWorkflowInfrastructure();
        builder.Services.AddOpenEndInfrastructure();

        builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromMinutes(20));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<MuffinsCapmanDbContext>();
                db.Database.Migrate();
            }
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
