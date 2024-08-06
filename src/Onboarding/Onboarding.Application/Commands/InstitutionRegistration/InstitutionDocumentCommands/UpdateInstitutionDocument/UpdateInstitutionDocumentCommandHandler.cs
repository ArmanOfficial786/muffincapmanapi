namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.UpdateInstitutionDocument;
public class UpdateInstitutionDocumentCommandHandler : IRequestHandler<UpdateInstitutionDocumentCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateInstitutionDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateInstitutionDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var InstitutionDocumentRepo = _unitOfWork.Repository<DirtyInstitutionDocument>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionDocuments)
                .FirstOrDefault();

            if (userReg == null || userReg.Institution == null || userReg.Institution.InstitutionDocuments == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Documents.Count == 0)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var Institution = userReg.Institution;
            var InstitutionDocuments = userReg.Institution.InstitutionDocuments;
            var reqIds = request.Documents.Select(x => x.Id);
            var removeDocs = InstitutionDocuments.Where(x => !reqIds.Contains(x.Id));
            if (removeDocs != null)
            {
                foreach (var doc in removeDocs)
                {

                    var deleteDoc = InstitutionDocumentRepo.GetById(doc.Id);
                    deleteDoc.Terminate();
                };
            }

            foreach (var document in request.Documents)
            {
                var documentType = documentRepo.GetById(document.DocumentTypeId);
                if (documentType == null)
                {
                    return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                }
                if (document.Id == null)
                {
                    DirtyInstitutionDocument? documentDetail = new(document.SeqNo, documentType, document.DocumentNo,
                        document.IssuedBy, document.IssueDate, document.File);
                    Institution.AddDocument(documentDetail);
                }
                else
                {
                    var documentToUpdate = InstitutionDocuments.FirstOrDefault(x => x.Id == document.Id);
                    documentToUpdate.updateInstitutionDocument(document.SeqNo, documentType, document.DocumentNo, document.IssuedBy, document.IssueDate, document.File);
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
