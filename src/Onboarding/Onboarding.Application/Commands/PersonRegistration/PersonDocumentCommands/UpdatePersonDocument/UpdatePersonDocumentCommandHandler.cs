using Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
using Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.DeletePersonDocument;

namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.UpdatePersonDocument;
public class UpdatePersonDocumentCommandHandler : IRequestHandler<UpdatenstitutionDocumentCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdatePersonDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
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
            var personDocuments = userReg.Person.Documents;
            var reqIds = request.Documents.Select(x => x.Id);
            var removeDocs = personDocuments.Where(x => !reqIds.Contains(x.Id));
            if (removeDocs != null)
            {
                foreach (var doc in removeDocs)
                {
                    await _sender.Send(new DeletePersonDocumentCommand(doc.Id));
                };
            }

            foreach (var document in request.Documents)
            {
                if (document.Id == null)
                {
                    var addDoc = new List<PersonDocumentModel>
                    {
                        new PersonDocumentModel(document.DocumentNo,document.IssuedBy, document.IssueDate, document.File, document.DocumentTypeId)
                    };
                    await _sender.Send(new CreatePersonDocumentCommand(request.SubmissionNo, addDoc));
                }
                else
                {
                    var documentToUpdate = personDocuments.FirstOrDefault(x => x.Id == document.Id);
                    var documentType = documentRepo.GetById(document.DocumentTypeId);
                    if (documentToUpdate == null || documentType == null)
                    {
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    documentToUpdate.UpdatePersonDocument(document.DocumentNo, document.IssuedBy, document.IssueDate, document.File, documentType);
                }
            }
            var person = userReg.Person;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
