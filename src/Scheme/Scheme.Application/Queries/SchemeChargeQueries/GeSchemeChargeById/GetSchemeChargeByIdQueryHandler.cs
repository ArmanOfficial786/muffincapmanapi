using MutualFund.Application.ViewModels.MutualScheme;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.SchemeChargeQueries.GeSchemeChargeById;
public class GetSchemeChargeByIdQueryHandler : IRequestHandler<GetSchemeChargeByIdQuery, Response<SchemeChargeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetSchemeChargeByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<SchemeChargeViewModel>> Handle(GetSchemeChargeByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<SchemeCharge>();
            SchemeChargeViewModel? scheme = await repo
            .GetSingleOrDefaultAsync<SchemeChargeViewModel>(x => x.Id == request.Id && x.ToDate == null, true, cancellationToken);
            if (scheme == null)
            {
                return Response<SchemeChargeViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<SchemeChargeViewModel>.SuccessResponse(scheme);
        }
        catch (Exception ex)
        {
            return Response<SchemeChargeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
