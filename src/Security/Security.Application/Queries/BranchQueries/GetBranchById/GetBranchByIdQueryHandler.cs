using AutoMapper;

namespace Security.Application.Queries.BranchQueries.GetBranchById;
public class GetBranchByIdQueryHandler : IRequestHandler<GetBranchByIdQuery, Response<BranchViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetBranchByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<BranchViewModel>> Handle(GetBranchByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var branchRepo = _unitOfWork.Repository<Branch>();

#pragma warning disable CS8603
            Branch branch = branchRepo
                .GetAll(x => x.Id == request.Id && x.ToDate == null, null, x => x.Agent, x => x.Role)
                .First();

            return Response<BranchViewModel>.SuccessResponse(_mapper.Map<BranchViewModel>(branch));
        }
        catch (Exception ex)
        {
            return Response<BranchViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
