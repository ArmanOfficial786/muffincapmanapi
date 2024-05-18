using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationType;
public class GetOccupationTypeQueryHandler : IRequestHandler<GetRelationTypeQuery, Response<List<LookupViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetOccupationTypeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<LookupViewModel>>> Handle(GetRelationTypeQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<RelationType>();
        await Task.Delay(0, cancellationToken);
        var relationTypes = repo.GetAll()
            .ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToList();
        if (relationTypes.Count == 0)
            return Response<List<LookupViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<LookupViewModel>>.SuccessResponse(relationTypes);
    }
}
