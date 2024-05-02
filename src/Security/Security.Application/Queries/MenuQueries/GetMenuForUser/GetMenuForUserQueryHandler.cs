using System.Linq;
using AutoMapper;

namespace Security.Application.Queries.MenuQueries.GetMenuForUser;
public class GetMenuForUserQueryHandler : IRequestHandler<GetMenuForUserQuery, Response<List<MenuViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetMenuForUserQueryHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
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
            foreach (UserRoleViewModel role in userWithRoles.Roles)
            {
                var gg = role.ModulePermissions.GroupBy(x => x.RoleModule.Name);
            }

            return Response<List<MenuViewModel>>.SuccessResponse(new List<MenuViewModel>());
        }
        catch (Exception ex)
        {
            return Response<List<MenuViewModel>>.FailureResponse(Errors.Exception(ex));
        }
        throw new NotImplementedException();
    }
}
