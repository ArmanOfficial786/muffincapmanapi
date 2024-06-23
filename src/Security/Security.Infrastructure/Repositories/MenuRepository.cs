using AutoMapper;
using Security.Domain.Entities;
using Shared.Infrastructure.Data;
using Shared.Infrastructure.Repositories;

namespace Security.Infrastructure.Repositories;
public class MenuRepository : GenericRepository<Menu>
{
    public MenuRepository(MuffinsCapmanDbContext context, IConfigurationProvider mapperConfig) : base(context, mapperConfig)
    {

    }
}
