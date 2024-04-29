using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public class GetAllBranchesQueryHandler : IRequestHandler<GetAllBranchesQuery, Response<List<BranchViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBranchesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<BranchViewModel>>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var branchRepo = _unitOfWork.Repository<Branch>();

#pragma warning disable CS8603
            List<Branch> branches = branchRepo
                .GetAll(null, null, x => x.Agent, x => x.Role)
                .ToList();

            return Response<List<BranchViewModel>>.SuccessResponse(_mapper.Map<List<BranchViewModel>>(branches));
        }
        catch (Exception ex)
        {
            return Response<List<BranchViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
