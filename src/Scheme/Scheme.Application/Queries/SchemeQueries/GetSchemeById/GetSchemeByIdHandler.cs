using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeQueries.GetSchemeById;
public class GetSchemeByIdHandler : IRequestHandler<GetSchemeByIdQuery, Response<SchemeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetSchemeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<SchemeViewModel>> Handle(GetSchemeByIdQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Scheme>();
        var scheme = await repo.GetByIdAsync(request.Id);
        return Response<SchemeViewModel>.SuccessResponse(_mapper.Map<SchemeViewModel>(scheme));
    }
}
