using AutoMapper.QueryableExtensions;
using MutualFund.Application.ViewModels.MutualNav;
using MutualFund.Application.ViewModels.MutualScheme;
using MutualFund.Domain.Entities.NavEntities;
using Shared.Domain.Constants;

namespace MutualFund.Application.Queries.NavQueries.GetAllNav;
public class GetAllNavQueryHandler : IRequestHandler<GetAllNavQuery, Response<List<NavViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllNavQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<List<NavViewModel>>> Handle(GetAllNavQuery request, CancellationToken cancellationToken)
    {       
        try
        {
            var repo = _unitOfWork.Repository<Nav>();
            var nav = await repo.GetListAsync<NavViewModel>(x => x.ToDate == null, null, true, cancellationToken);
            return Response<List<NavViewModel>>.SuccessResponse(nav);
        }
        catch (Exception ex)
        {
            return Response<List<NavViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}


