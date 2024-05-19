using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Queries.Lookup.DocumentTypeQueries.GetDocumentType;


public class GetDocumentTypesQueryHandler : IRequestHandler<GetDocumentTypesQuery, Response<List<LookupViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetDocumentTypesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<LookupViewModel>>> Handle(GetDocumentTypesQuery request, CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<DocumentType>();
        var documentTypes = repo.GetAll().ProjectTo<LookupViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellationToken);
        if (documentTypes.Count == 0)
            return Response<List<LookupViewModel>>.FailureResponse(Errors.NotFound);
        else
            return Response<List<LookupViewModel>>.SuccessResponse(documentTypes);
    }
}
