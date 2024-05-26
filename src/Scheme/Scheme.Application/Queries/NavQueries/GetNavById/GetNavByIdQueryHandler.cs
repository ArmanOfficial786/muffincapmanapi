using MutualFund.Application.ViewModels.MutualNav;
using MutualFund.Domain.Entities.NavEntities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.NavQueries.GetNavById;
internal class GetNavByIdQueryHandler : IRequestHandler<GetNavByIdQuery, Response<NavViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetNavByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<NavViewModel>> Handle(GetNavByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Nav>();
            NavViewModel? scheme = await repo
            .GetSingleOrDefaultAsync<NavViewModel>(x => x.Id == request.Id && x.ToDate == null, true, cancellationToken);
            if (scheme == null)
            {
                return Response<NavViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<NavViewModel>.SuccessResponse(scheme);
        }
        catch (Exception ex)
        {
            return Response<NavViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}

