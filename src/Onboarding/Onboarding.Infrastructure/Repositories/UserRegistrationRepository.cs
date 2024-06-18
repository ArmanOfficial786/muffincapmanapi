using System.ComponentModel;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Onboarding.Domain.Entities;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Repositories;

namespace Onboarding.Infrastructure.Repositories;

public class UserRegistrationRepository : GenericRepository<UserRegistration>
{
    public UserRegistrationRepository(MuffinsCapmanDbContext context, IConfigurationProvider mapperConfig) : base(context, mapperConfig)
    {
    }

    public  override  async Task<UserRegistration?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        try
        {
            Guid Id = Guid.Parse(Convert.ToString(id)!);
            return await dbSet
                .Where(x => x.Id == Id)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Contacts)
                    .ThenInclude(x => x.Country)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Addresses)
                    .ThenInclude(x=>x.Country)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Documents)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Occupations)
                .Include(x => x.Person)
                    .ThenInclude(x => x!.Relatives)
                .SingleOrDefaultAsync();

        }
        catch (Exception)
        {
            throw new Exception("Invalid Id");
        }
    }
}
