namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;

public class UpdateDocumentTypeCommandHandler
    : IRequestHandler<UpdateDocumentTypeCommand, Response<DocumentTypeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateDocumentTypeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<DocumentTypeViewModel>> Handle(
        UpdateDocumentTypeCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var repo = _unitOfWork.Repository<DocumentType>();
            var entityToUpdate = await repo.GetByIdAsync(request.Id);
            if (entityToUpdate == null)
            {
                return Response<DocumentTypeViewModel>.FailureResponse(Errors.NotFound);
            }
            entityToUpdate.UpdateDocumentType(
                request.NameEng,
                request.NameAlt,
                request.Required,
                request.HasIssuedBy,
                request.HasIssuedDate,
                request.TypeCode,
                request.Note,
                request.Sample,
                request.RequiredIf
            );
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            var resp = _mapper.Map<DocumentTypeViewModel>(entityToUpdate);
            return Response<DocumentTypeViewModel>.SuccessResponse(
                resp,
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<DocumentTypeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
