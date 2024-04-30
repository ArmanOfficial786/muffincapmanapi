using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public class GetAllBranchesQueryHandler : IRequestHandler<GetAllBranchesQuery, Response<List<BranchListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBranchesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<BranchListViewModel>>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var branchRepo = _unitOfWork.Repository<Branch>();

            List<BranchListViewModel> branches = branchRepo
                .GetAll(x => x.ToDate == null)
                .ProjectTo<BranchListViewModel>(_mapper.ConfigurationProvider)
                .ToList();

            return Response<List<BranchListViewModel>>.SuccessResponse(branches);
        }
        catch (Exception ex)
        {
            return Response<List<BranchListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
