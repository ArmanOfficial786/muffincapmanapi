namespace Common.Application.Queries.Lookup.OccupationTypeQueries.GetOccupationTypeById;
public class GetOccupationTypeByIdQueryHandler : IRequestHandler<GetOccupationTypeByIdQuery, Response<List<LookupViewModel>>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetOccupationTypeByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<LookupViewModel>>> Handle(GetOccupationTypeByIdQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<OccupationType>();
        var relationTypes = await repo.GetAll(x => x.Id == request.id)
            .ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToListAsync();
        if (relationTypes.Count == 0)
            return Response<List<LookupViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<LookupViewModel>>.SuccessResponse(relationTypes);
    }
}
