using Microsoft.Extensions.DependencyInjection;
using Workflow.Application.Interfaces;
using Workflow.Infrastructure.Services;

namespace Workflow.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddWorkflowInfrastructure(this IServiceCollection services)
    {
        _ = services.AddScoped<IVerificationService, VerificationService>();

        return services;
    }
}
