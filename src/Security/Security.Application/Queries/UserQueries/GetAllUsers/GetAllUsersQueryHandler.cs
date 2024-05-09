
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
            Guid branchId = _currentUserService.BranchId ?? throw new UnauthorizedAccessException();
            int companyId = _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var userRepo = _unitOfWork.Repository<User>();

            Filter filter = new() { 
                PageNumber = request.pageNumber, 
                PageSize = request.pageSize, 
                Params = request.filters ?? new List<FilterParam>(), 
                Sort = request.sortBy ?? new List<SortParam>() 
            };

            PaginatedData<UserListViewModel> users = await userRepo
                .GetPaginatedListAsync<UserListViewModel>(filter, x => x.Company.Id == companyId, cancellationToken);


            //GetListAsync<UserListViewModel>(x => x.Company.Id == companyId);
            return Response<PaginatedData<UserListViewModel>>.SuccessResponse(users);
        }
        catch (Exception ex)
        {
            return Response<PaginatedData<UserListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
