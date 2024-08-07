namespace Common.Application.Queries.Lookup.RelationTypesQueries.GetRelationTypeById;
public class GetRelationTypeByIdQueryHandler : IRequestHandler<GetRelationTypeByIdQuery, Response<List<RelationTypeViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetRelationTypeByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<RelationTypeViewModel>>> Handle(GetRelationTypeByIdQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<RelationType>();
        var relationTypes = await repo.GetListAsync<RelationTypeViewModel>(x => x.Id == request.id);
        if (relationTypes.Count == 0)
            return Response<List<RelationTypeViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<RelationTypeViewModel>>.SuccessResponse(relationTypes);
    }
}
