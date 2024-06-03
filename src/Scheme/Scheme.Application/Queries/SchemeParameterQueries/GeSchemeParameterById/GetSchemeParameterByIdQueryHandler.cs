using MutualFund.Application.ViewModels.MutualScheme;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.SchemeParameterQueries.GeSchemeParameterById;
public class GetSchemeParameterByIdQueryHandler : IRequestHandler<GetSchemeParameterByIdQuery, Response<SchemeParameterViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetSchemeParameterByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<SchemeParameterViewModel>> Handle(GetSchemeParameterByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<SchemeParameter>();
            SchemeParameterViewModel? scheme = await repo
                .GetSingleOrDefaultAsync<SchemeParameterViewModel>(x => x.Id == request.Id && x.ToDate == null, true, cancellationToken);
            if (scheme == null)
            {
                return Response<SchemeParameterViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<SchemeParameterViewModel>.SuccessResponse(scheme);
        }
        catch (Exception ex)
        {
            return Response<SchemeParameterViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
