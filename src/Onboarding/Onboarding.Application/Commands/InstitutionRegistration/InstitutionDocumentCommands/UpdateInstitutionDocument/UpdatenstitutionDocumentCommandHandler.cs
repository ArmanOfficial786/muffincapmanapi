using Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.CreateInstitutionDocument;
using Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.DeleteInstitutionDocument;

namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.UpdateInstitutionDocument;
public class UpdateInstitutionDocumentCommandHandler : IRequestHandler<UpdatenstitutionDocumentCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdateInstitutionDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdatenstitutionDocumentCommand request, CancellationToken cancellationToken)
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
            var InstitutionDocuments = userReg.Institution.InstitutionDocuments;
            var reqIds = request.Documents.Select(x => x.Id);
            var removeDocs = InstitutionDocuments.Where(x => !reqIds.Contains(x.Id));
            if (removeDocs != null)
            {
                foreach (var doc in removeDocs)
                {
                    await _sender.Send(new DeleteInstitutionDocumentCommand(doc.Id));
                };
            }

            foreach (var document in request.Documents)
            {
                if (document.Id == null)
                {
                    var addDoc = new List<InstitutionDocumentModel>
                    {
                        new InstitutionDocumentModel(document.SeqNo,document.DocumentNo,document.IssuedBy, document.IssueDate, document.File, document.DocumentTypeId)
                    };
                    await _sender.Send(new CreateInstitutionDocumentCommand(request.SubmissionNo, addDoc));
                }
                else
                {
                    var documentToUpdate = InstitutionDocuments.FirstOrDefault(x => x.Id == document.Id);
                    var documentType = documentRepo.GetById(document.DocumentTypeId);
                    if (documentToUpdate == null || documentType == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    documentToUpdate.updateInstitutionDocument(document.SeqNo, documentType, document.DocumentNo, document.IssuedBy, document.IssueDate, document.File);
                }
            }
            var Institution = userReg.Institution;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
