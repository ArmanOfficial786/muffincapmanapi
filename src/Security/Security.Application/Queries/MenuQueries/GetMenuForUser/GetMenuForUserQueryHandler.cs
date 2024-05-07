using System.Diagnostics.CodeAnalysis;
using System.Linq;
using AutoMapper;

namespace Security.Application.Queries.MenuQueries.GetMenuForUser;
public class GetMenuForUserQueryHandler : IRequestHandler<GetMenuForUserQuery, Response<List<MenuViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public GetMenuForUserQueryHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Response<List<MenuViewModel>>> Handle(GetMenuForUserQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            Guid userId = _currentUserService.UserId ?? throw new UnauthorizedAccessException();

            var userRepo = _unitOfWork.Repository<User>();

            UserWithRoleViewModel? userWithRoles = await userRepo.GetSingleOrDefaultAsync<UserWithRoleViewModel>(x => x.Id == userId, true, cancellationToken);

            if (userWithRoles == null)
            {
                return Response<List<MenuViewModel>>.FailureResponse(Errors.NotFound);
            }

            List<MenuViewModel> result = [];
            HashSet<ModuleForUserRoleViewModel> uniqueModules = new(new ModuleForUserRoleComparator());

            foreach (UserRoleViewModel role in userWithRoles.Roles)
            {
                var modulesWithReadOrWritePermission = role.ModulePermissions
                    .Where(x => x.Permission == Permission.Read || x.Permission == Permission.Write)
                    .GroupBy<ModulePermissionForUserRoleViewModel, string, ModulePermissionForUserRoleViewModel>(x => x.RoleModule.Name!, x => x)
                    .Select(x => x.First().RoleModule);
                uniqueModules.UnionWith(modulesWithReadOrWritePermission);
            }

            foreach (ModulePermissionForUserRoleViewModel userModulePermission in userWithRoles.UserModulePermissionList)
            {
                uniqueModules.Add(userModulePermission.RoleModule);
            }

            var modulesGroupedByAppName = uniqueModules
                .GroupBy<ModuleForUserRoleViewModel, string, ModuleForUserRoleViewModel>(x => x.ApplicationName!, x => x);
            foreach (var appWithModules in modulesGroupedByAppName)
            {
                List<MenuViewModel> children = appWithModules.Select(x => x.MenuDetail).ToList();
                result.Add(new MenuViewModel(appWithModules.First().MenuDetail.ParentId ?? new Guid(), appWithModules.Key, appWithModules.Key.ToLower(), children));
            }

            return Response<List<MenuViewModel>>.SuccessResponse(result);
        }
        catch (Exception ex)
        {
            return Response<List<MenuViewModel>>.FailureResponse(Errors.Exception(ex));
        }
        throw new NotImplementedException();
    }
}

public class ModuleForUserRoleComparator : IEqualityComparer<ModuleForUserRoleViewModel>
{
    public bool Equals(ModuleForUserRoleViewModel? x, ModuleForUserRoleViewModel? y)
    {
        if (x == null || y == null)
        {
            return false;
        }
        return x.ApplicationName == y.ApplicationName && x.Name == y.Name;
    }

    public int GetHashCode([DisallowNull] ModuleForUserRoleViewModel obj)
    {
        return 1;
    }
}
