namespace Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationType;
public class GetOccupationTypeQueryHandler : IRequestHandler<GetRelationTypeQuery, Response<List<RelationTypeViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetOccupationTypeQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<RelationTypeViewModel>>> Handle(GetRelationTypeQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<RelationType>();
        await Task.Delay(0, cancellationToken);
        var relationTypes = repo.GetAll()
            .ProjectTo<RelationTypeViewModel>(_mapper.ConfigurationProvider).ToList();
        if (relationTypes.Count == 0)
            return Response<List<RelationTypeViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<RelationTypeViewModel>>.SuccessResponse(relationTypes);
    }
}
