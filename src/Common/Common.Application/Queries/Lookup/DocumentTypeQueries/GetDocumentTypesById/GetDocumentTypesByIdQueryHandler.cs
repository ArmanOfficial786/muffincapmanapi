namespace Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentTypesById;
public class GetDocumentTypesByIdQueryHandler : IRequestHandler<GetDocumentTypesByIdQuery, Response<List<DocumentTypeViewModel>>>
{

    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;
    public GetDocumentTypesByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<DocumentTypeViewModel>>> Handle(GetDocumentTypesByIdQuery request, CancellationToken cancellation)
    {
        var repo = _unitOfWork.Repository<DocumentType>();
        var documentTypes = await repo.GetListAsync<DocumentTypeViewModel>(x => x.Id == request.id);
        if (documentTypes.Count == 0)
            return Response<List<DocumentTypeViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<DocumentTypeViewModel>>.SuccessResponse(documentTypes);
    }
}
