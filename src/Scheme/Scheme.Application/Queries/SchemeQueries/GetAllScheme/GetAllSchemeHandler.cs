using AutoMapper.QueryableExtensions;
using Security.Domain.Entities;

namespace MutualFund.Application.Queries.SchemeQueries.GetAllScheme;
internal class GetAllSchemeHandler : IRequestHandler<GetAllSchemeQuery, Response<List<SchemeViewModal>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchemeHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<SchemeViewModal>>> Handle(GetAllSchemeQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<Agent>();
        List<SchemeViewModal> agents = repo.GetAll().ProjectTo<SchemeViewModal>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellationToken);
        return Response<List<SchemeViewModal>>.SuccessResponse(agents);
    }
}
