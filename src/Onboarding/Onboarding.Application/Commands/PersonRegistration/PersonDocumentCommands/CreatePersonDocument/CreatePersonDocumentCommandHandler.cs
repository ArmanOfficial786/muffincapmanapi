namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.CreatePersonDocument;
public class CreatePersonDocumentCommandHandler : IRequestHandler<CreatePersonDocumentCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonDocumentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(CreatePersonDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonDocument>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Documents)
                .FirstOrDefault();

            if (userReg == null || userReg.Person == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;

            if (request.Documents.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var personAge = person.GetAge();

            if (personAge < 18)
            {
                var hasParentCitizenship = request.Documents.Any(document =>
                {
                    var documentType = documentRepo.GetById(document.DocumentTypeId);
                    return documentType != null && documentType.TypeCode == DocumentTypeEnum.ParentCitizenship;
                });
                if (!hasParentCitizenship)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.ParentCitizenshipRequired);
                }
            }
            foreach (var document in request.Documents)
            {
                var documentType = documentRepo.GetById(document.DocumentTypeId);
                if (documentType == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                }

                DirtyPersonDocument? documentDetail = new(document.DocumentNo,
                                    document.IssuedBy, document.IssueDate, document.File, documentType);
                person.AddDocument(documentDetail);
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
