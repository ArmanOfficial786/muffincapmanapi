
using AutoMapper;

namespace Security.Application.Queries.UserQueries.GetAllUsers;
public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Response<PaginatedData<UserListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<PaginatedData<UserListViewModel>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var branchId = _currentUserService.BranchId ?? throw new UnauthorizedAccessException();
            var companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var userRepo = _unitOfWork.Repository<User>();

            var filter = _mapper.Map<Filter>(request);

            var users = await userRepo
                .GetPaginatedListAsync<UserListViewModel>(
                filter,
                x => x.Company.Id == companyId && x.UserStatuses.Any(s => !s.ToDate.HasValue || s.ToDate.Value > DateTime.UtcNow),
                cancellationToken
            );

            return Response<PaginatedData<UserListViewModel>>.SuccessResponse(users);
        }
        catch (Exception ex)
        {
            return Response<PaginatedData<UserListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
