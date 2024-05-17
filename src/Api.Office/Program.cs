using Api.Office.Configuration;
using Common.Application;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Onboarding.Application;
using Security.Application;
using MutualFund.Application;
using Security.Infrastructure;
using Shared.Application;
using Shared.Application.Configuration;
using Shared.Infrastructure;
namespace Api.Office;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.Configure<AppConfig>(builder.Configuration.GetSection("AppConfig"));
        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
            options.MapType<DateOnly>(() => new OpenApiSchema
            {
                Type = "string",
                Format = "date",
                Example = new OpenApiString("2022-01-01")
            })
        );
        builder.Services.AddSecurityApplication();
        builder.Services.AddSecurityInfrastructure();
        builder.Services.AddCoreServices(builder.Configuration);
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddOnboarding();
        builder.Services.AddSharedApplicationService();
        builder.Services.AddCommonApplicationService();
        builder.Services.MutualFund();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseExceptionHandler(options => { });

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
