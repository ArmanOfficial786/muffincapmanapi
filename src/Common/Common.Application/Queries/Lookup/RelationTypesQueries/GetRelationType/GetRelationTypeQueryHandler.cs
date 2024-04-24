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

    public async Task<Response<List<LookupViewModel>>> Handle(GetRelationTypeQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<RelationType>();
        var relationTypes = await repo.GetAll()
            .ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToListAsync();
        if (relationTypes.Count == 0)
            return Response<List<LookupViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<LookupViewModel>>.SuccessResponse(relationTypes); 
    }
}
