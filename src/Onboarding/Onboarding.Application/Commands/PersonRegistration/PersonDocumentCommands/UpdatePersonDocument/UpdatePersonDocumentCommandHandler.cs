namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.UpdatePersonDocument;
public class UpdatePersonDocumentCommandHandler : IRequestHandler<UpdatenstitutionDocumentCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdatePersonDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatenstitutionDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var personDocumentRepo = _unitOfWork.Repository<DirtyPersonDocument>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Documents)
                .FirstOrDefault();

            if (userReg == null || userReg.Person == null || userReg.Person.Documents == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Documents.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var person = userReg.Person;

            var personDocuments = userReg.Person.Documents;
            var reqIds = request.Documents.Select(x => x.Id);
            var removeDocs = personDocuments.Where(x => !reqIds.Contains(x.Id));
            if (removeDocs != null)
            {
                foreach (var doc in removeDocs)
                {
                    var deleteDoc = personDocumentRepo.GetById(doc.Id);
                    deleteDoc.Terminate();
                };
            }

            foreach (var document in request.Documents)
            {
                var documentType = documentRepo.GetById(document.DocumentTypeId);
                if (documentType == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                }
                if (document.Id == null)
                {
                    DirtyPersonDocument? documentDetail = new(document.DocumentNo, document.IssuedBy, document.IssueDate,
                        document.File, documentType);
                    person.AddDocument(documentDetail);
                }
                else
                {
                    var documentToUpdate = personDocuments.FirstOrDefault(x => x.Id == document.Id);
                    documentToUpdate.UpdatePersonDocument(document.DocumentNo, document.IssuedBy, document.IssueDate,
                        document.File, documentType);
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
