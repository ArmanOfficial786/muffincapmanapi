namespace Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentTypesById;
public class GetDocumentTypesByIdQueryHandler : IRequestHandler<GetDocumentTypesByIdQuery, Response<List<LookupViewModel>>>
{

    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetDocumentTypesByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<LookupViewModel>>> Handle(GetDocumentTypesByIdQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<DocumentType>();
        var documentTypes = await repo.GetAll(x => x.Id == request.id)
            .ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToListAsync();
        if (documentTypes.Count == 0)
            return Response<List<LookupViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<LookupViewModel>>.SuccessResponse(documentTypes);
    }
}
