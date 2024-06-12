using AutoMapper;

namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public class GetAllBranchesQueryHandler : IRequestHandler<GetAllBranchesQuery, Response<PaginatedData<BranchListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public GetAllBranchesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<PaginatedData<BranchListViewModel>>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var agentId = _currentUserService.AgentId ?? throw new UnauthorizedAccessException();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var filter = _mapper.Map<Filter>(request);
            var branches = await branchRepo
                .GetPaginatedListAsync<BranchListViewModel>(filter, x => x.Agent.Id == agentId && x.ToDate == null, cancellationToken);

            return Response<PaginatedData<BranchListViewModel>>.SuccessResponse(branches);
        }
        catch (Exception ex)
        {
            return Response<PaginatedData<BranchListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
