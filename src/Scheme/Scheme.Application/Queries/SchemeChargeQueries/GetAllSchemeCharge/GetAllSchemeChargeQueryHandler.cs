using AutoMapper.QueryableExtensions;
using MutualFund.Application.Queries.SchemeChargeCommand.GetAllSchemeCharge;
using Security.Domain.Entities;

namespace MutualFund.Application.Queries.SchemeChargeQueries.GetAllSchemeCharge;
public  class GetAllSchemeChargeQueryHandler : IRequestHandler<GetAllSchemeChargeQuery, Response<List<SchemeChargeViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchemeChargeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<SchemeChargeViewModel>>> Handle(GetAllSchemeChargeQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<SchemeCharge>();
        List<SchemeChargeViewModel> agents = repo.GetAll().ProjectTo<SchemeChargeViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellationToken);
        return Response<List<SchemeChargeViewModel>>.SuccessResponse(agents);
    }

     
}
