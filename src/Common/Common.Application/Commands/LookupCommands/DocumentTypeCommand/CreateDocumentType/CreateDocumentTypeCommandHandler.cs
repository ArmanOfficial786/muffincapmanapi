namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;

public class CreateDocumentTypeCommandHandler
    : IRequestHandler<CreateDocumentTypeCommand, Response<DocumentTypeViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateDocumentTypeCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<DocumentTypeViewModel>> Handle(
        CreateDocumentTypeCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var repo = _unitOfWork.Repository<DocumentType>();
            var companyId =
                _currentUserService.CompanyId ?? throw new UnauthorizedAccessException();
            var companyRepo = _unitOfWork.Repository<Company>();
            var company = (
                await companyRepo.GetSingleOrDefaultAsync(
                    x => x.Id == companyId,
                    false,
                    cancellationToken
                )
            )!;
            DocumentType entity =
                new(
                    company,
                    request.NameEng,
                    request.NameAlt,
                    request.TypeCode,
                    null,
                    request.Required,
                    request.HasIssuedBy,
                    request.HasIssuedDate,
                    request.Note,
                    request.Sample,
                    request.RequiredIf
                );
            _ = await repo.InsertAsync(entity);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var resp = _mapper.Map<DocumentTypeViewModel>(entity);
            return Response<DocumentTypeViewModel>.SuccessResponse(
                resp,
                Messages.SavedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<DocumentTypeViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
