namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;
public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateDocumentTypeCommand, Response<DocumentTypeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateDocumentTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<DocumentTypeViewModel>> Handle(CreateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<DocumentType>();
            DocumentType entity = new(request.NameEng, request.NameAlt, null, request.Required,
                request.HasIssuedBy, request.HasIssuedDate);
            await repo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<DocumentTypeViewModel>(entity);
            return Response<DocumentTypeViewModel>.SuccessResponse(resp, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<DocumentTypeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
