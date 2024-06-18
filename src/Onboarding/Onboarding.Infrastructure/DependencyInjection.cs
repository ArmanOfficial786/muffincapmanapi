using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Onboarding.Domain.Entities;
using Onboarding.Infrastructure.Repositories;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Repositories;

namespace Onboarding.Infrastructure;
public static class DependencyInjection
{
    public static void AddOnboardingInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IRepository<UserRegistration>, UserRegistrationRepository>();
        /*
        services.AddScoped(typeof(IRepository<UserRegistration>), u =>
        {
            var context = u.GetService<MuffinsCapmanDbContext>();
            var mapper = u.GetService<IMapper>();
            if (context != null && mapper != null)
                return new UserRegistrationRepository(context, mapper.ConfigurationProvider);
            else
                throw new Exception("DbContext or Mapper not injected");
        });
        */
    }
}
