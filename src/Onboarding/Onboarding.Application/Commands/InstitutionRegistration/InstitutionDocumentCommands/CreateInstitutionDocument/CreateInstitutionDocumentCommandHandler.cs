namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.CreateInstitutionDocument;
public class CreateInstitutionDocumentCommandHandler : IRequestHandler<CreateInstitutionDocumentCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateInstitutionDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(CreateInstitutionDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyInstitutionDocument>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionDocuments)
                .FirstOrDefault();

            if (userReg == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Institution == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            var Institution = userReg.Institution;

            if (request.Documents.Count == 0)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }

            foreach (var document in request.Documents)
            {

                var documentType = documentRepo.GetById(document.DocumentTypeId);                
                if (documentType == null)
                {
                    return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                }
                DirtyInstitutionDocument? documentDetail = new(document.SeqNo, documentType, document.DocumentNo,
                                    document.IssuedBy, document.IssueDate, document.File);
                Institution.AddDocument(documentDetail);
            }
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
