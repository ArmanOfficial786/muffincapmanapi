using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.OccupationTypeQueries.GetOccupationType;
public class GetOccupationTypeQueryHandler : IRequestHandler<GetOccupationTypeQuery, Response<List<LookupViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetOccupationTypeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<LookupViewModel>>> Handle(GetOccupationTypeQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<OccupationType>();
        var relationTypes = repo.GetAll()
            .ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellation);
        if (relationTypes.Count == 0)
            return Response<List<LookupViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<LookupViewModel>>.SuccessResponse(relationTypes);
    }
}
