using AutoMapper;

namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public class GetAllBranchesQueryHandler : IRequestHandler<GetAllBranchesQuery, Response<List<BranchListViewModel>>>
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

    public async Task<Response<List<BranchListViewModel>>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            Guid agentId = _currentUserService.AgentId ?? throw new UnauthorizedAccessException();
            var branchRepo = _unitOfWork.Repository<Branch>();

            Filter filter = _mapper.Map<Filter>(request);
            List<BranchListViewModel> branches = await branchRepo
                .GetListAsync<BranchListViewModel>(x => x.Agent.Id == agentId && x.ToDate == null, null, true, cancellationToken);

            return Response<List<BranchListViewModel>>.SuccessResponse(branches);
        }
        catch (Exception ex)
        {
            return Response<List<BranchListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
