using AutoMapper.QueryableExtensions;
using MutualFund.Application.ViewModels.MutualScheme;
using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Application.Queries.SchemeChargeQueries.GetAllSchemeCharge;
public class GetAllSchemeSchemeQueryHandler : IRequestHandler<GetAllSchemeChargeQuery, Response<List<SchemeChargeViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllSchemeSchemeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<SchemeChargeViewModel>>> Handle(GetAllSchemeChargeQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<SchemeCharge>();
        var schemecharge = await repo
                .GetListAsync<SchemeChargeViewModel>(x => x.ToDate == null, null, true, cancellationToken);
        return Response<List<SchemeChargeViewModel>>.SuccessResponse(schemecharge);
        
    }


}
