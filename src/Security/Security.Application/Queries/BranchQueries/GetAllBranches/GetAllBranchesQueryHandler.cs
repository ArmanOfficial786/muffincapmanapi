using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.BranchQueries.GetAllBranches;
public class GetAllBranchesQueryHandler : IRequestHandler<GetAllBranchesQuery, Response<List<BranchShortViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllBranchesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<BranchShortViewModel>>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var branchRepo = _unitOfWork.Repository<Branch>();

            List<BranchShortViewModel> branches = branchRepo
                .GetAll()
                .ProjectTo<BranchShortViewModel>(_mapper.ConfigurationProvider)
                .ToList();

            return Response<List<BranchShortViewModel>>.SuccessResponse(branches);
        }
        catch (Exception ex)
        {
            return Response<List<BranchShortViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
