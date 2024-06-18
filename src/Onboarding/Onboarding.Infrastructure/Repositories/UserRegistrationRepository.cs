using System.ComponentModel;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Onboarding.Domain.Entities;
using Shared.Infrastructure.Repositories;

namespace Onboarding.Infrastructure.Repositories;

public class UserRegistrationRepository : GenericRepository<UserRegistration>
{
    public UserRegistrationRepository(DbContext context, IConfigurationProvider mapperConfig) : base(context, mapperConfig)
    {
    }

    public override async Task<UserRegistration?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        try
        {
            Guid Id = Guid.Parse(Convert.ToString(id)!);
            return await dbSet
                .Where(x => x.Id == Id)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Contacts)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Addresses)
                .SingleOrDefaultAsync();
        }
        catch (Exception)
        {
            throw new Exception("Invalid Id");
        }
    }
}
