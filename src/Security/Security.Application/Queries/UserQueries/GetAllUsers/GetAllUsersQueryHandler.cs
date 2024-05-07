
using AutoMapper;

namespace Security.Application.Queries.UserQueries.GetAllUsers;
public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Response<List<UserListViewModel>>>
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

    public async Task<Response<List<UserListViewModel>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        try
        {
            Guid branchId = _currentUserService.BranchId ?? throw new UnauthorizedAccessException();
            int companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var userRepo = _unitOfWork.Repository<User>();

            List<UserListViewModel> users = await userRepo.GetListAsync<UserListViewModel>(x => x.Company.Id == companyId);
            return Response<List<UserListViewModel>>.SuccessResponse(users);
        }
        catch (Exception ex)
        {
            return Response<List<UserListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
