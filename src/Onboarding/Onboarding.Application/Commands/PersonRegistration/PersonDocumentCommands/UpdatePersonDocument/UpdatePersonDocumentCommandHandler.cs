namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.UpdatePersonDocument;
public class UpdatePersonDocumentCommandHandler : IRequestHandler<UpdatePersonDocumentCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdatePersonDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatePersonDocumentCommand request, CancellationToken cancellationToken)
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

            if (userReg == null || userReg.Person == null || userReg.Person.Contacts == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Documents.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var personDocuments= userReg.Person.Documents; 

            foreach (var document in request.Documents)
            {
                DirtyPersonDocument? documentToUpdate = personDocuments.FirstOrDefault(x => x.Id == document.Id);
                var documentType = documentRepo.GetById(document.DocumentTypeId); 
                if (documentToUpdate == null || documentType==null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                } 
                documentToUpdate.UpdatePersonDocument(document.DocumentNo,document.IssuedBy, document.IssueDate, document.File, documentType);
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
