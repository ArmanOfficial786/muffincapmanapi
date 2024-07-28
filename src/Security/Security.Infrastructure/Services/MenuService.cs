using Microsoft.EntityFrameworkCore;
using Security.Application.Interfaces;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Infrastructure.Data;

namespace Security.Infrastructure.Services;

class MenuService : IMenuService
{
    private readonly DbContext _context;
    private readonly ICurrentUserService _currentUserService;
    public MenuService(MuffinsCapmanDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }
    public List<Menu> GetMenus()
    {
        /*
        var list = 
            from module in _context.Set<Module>()
            let menu = module.Menu
            from permission in module.ModulePermissions
            from role in permission.Roles
            join roleUser in _context.Set<UserRole>() on role equals roleUser.Role
            join user in _context.Set<User>() on roleUser.Id  user.UserRoles
            join user in context.Set<User>() on _currentUserService.UserId equals user.Id
            from userRole in user.UserRoles
            where (stepUser.User.Id == _currentUserService.UserId
                || stepRole.Role == userRole.Role)
                && (requestProcess == null || wfStep.Initial == true)
            select new {};

        var result = await list.ToListAsync();

        */
        return default!;
    }
}
