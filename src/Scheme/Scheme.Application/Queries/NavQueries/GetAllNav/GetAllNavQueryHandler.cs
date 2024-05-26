using AutoMapper.QueryableExtensions;
using MutualFund.Application.ViewModels.MutualNav;
using MutualFund.Domain.Entities.NavEntities;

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
        var repo = _unitOfWork.Repository<Nav>();
        List<NavViewModel> agents = repo.GetAll().ProjectTo<NavViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellationToken);
        return Response<List<NavViewModel>>.SuccessResponse(agents);
    }


}


