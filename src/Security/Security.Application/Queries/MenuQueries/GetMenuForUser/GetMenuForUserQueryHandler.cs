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

            var userRoles = userRepo.GetListAsync<UserWithRoleViewModel>(x => x.Id == userId);

            return Response<List<MenuViewModel>>.SuccessResponse(new List<MenuViewModel>());
        }
        catch (Exception ex)
        {
            return Response<List<MenuViewModel>>.FailureResponse(Errors.Exception(ex));
        }
        throw new NotImplementedException();
    }
}
