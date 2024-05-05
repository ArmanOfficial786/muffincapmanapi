namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public class CreatePersonDocumentCommandHandler : IRequestHandler<CreatePersonDocumentCommand, Response<PersonDocumentQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonDocumentQueryViewModel>> Handle(CreatePersonDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonDocument>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();

            var documentType = documentRepo.GetById(request.DocumentTypeId);
            if (documentType == null)
            {
                return Response<PersonDocumentQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            DirtyPersonDocument? entity = new(request.DocumentNo,
                                "user", null, request.File, documentType);
            await addressRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonDocumentQueryViewModel>(entity);
            return Response<PersonDocumentQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonDocumentQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
