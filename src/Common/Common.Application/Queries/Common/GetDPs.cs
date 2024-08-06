namespace Common.Application.Queries.Common;

public record GetDPsQuery : IRequest<Response<List<DPViewModel>>>;
public class GetDPsHandler : IRequestHandler<GetDPsQuery, Response<List<DPViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDPsHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<DPViewModel>>> Handle(GetDPsQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<DP>();
        var resp = await repo.GetListAsync<DPViewModel>(x => x.Status == Shared.Domain.Enums.Status.Active, null, true, cancellationToken);
        if (resp.Count == 0)
            return Response<List<DPViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<DPViewModel>>.SuccessResponse(resp);

    }
}
