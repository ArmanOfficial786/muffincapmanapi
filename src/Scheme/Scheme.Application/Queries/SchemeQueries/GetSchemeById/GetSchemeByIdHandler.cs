



using MutualFund.Application.ViewModals.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeQueries.GetSchemeById;
public class GetSchemeByIdHandler : IRequestHandler<GetSchemeByIdQuery, Response<SchemeViewModal>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetSchemeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<SchemeViewModal>> Handle(GetSchemeByIdQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Scheme>();
        var agent = await repo.GetByIdAsync(request.Id);
        return Response<SchemeViewModal>.SuccessResponse(_mapper.Map<SchemeViewModal>(agent));
    }
}
