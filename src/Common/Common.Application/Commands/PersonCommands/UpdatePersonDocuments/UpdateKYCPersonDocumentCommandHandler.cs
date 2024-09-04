using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonDocuments;
public class UpdateKYCPersonDocumentCommandHandler : IRequestHandler<UpdateKYCPersonDocumentCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;
    public UpdateKYCPersonDocumentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdateKYCPersonDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var docTypeRepo = _unitOfWork.Repository<DocumentType>();

            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person!.Documents)
                .SingleOrDefault();
            if (customerUser == null || customerUser.Customer.Person == null || customerUser.Customer.Person.Documents == null)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Person.Documents.Count; i++)
            {
                KYCDocumentViewModel requestDocument = request.Documents[i];
                DocumentType documentType = (await docTypeRepo.GetSingleOrDefaultAsync(d => d.Id == requestDocument.DocumentTypeId, false, cancellationToken)) 
                                                ?? throw new Exception("Invalid Document Type");
                customerUser.Customer.Person.Documents
                    .ElementAt(i)
                    .UpdatePersonDocument(
                        requestDocument.DocumentNo,
                        requestDocument.IssuedBy,
                        requestDocument.IssueDate,
                        requestDocument.File,
                        documentType
                );
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(
                _mapper.Map<PersonQueryViewModel>(customerUser!.Customer.Person),
                Messages.UpdatedSuccessfully
           );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
