namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionDocuments;

public class UpdateKYCInstitutionDocumentCommandHandler
    : IRequestHandler<UpdateKYCInstitutionDocumentCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCInstitutionDocumentCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(
        UpdateKYCInstitutionDocumentCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var docTypeRepo = _unitOfWork.Repository<DocumentType>();

            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(
                    x => x.Customer.Id == customerId,
                    null,
                    x => x.Customer.Institution!.InstitutionDocuments
                )
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Institution == null
                || customerUser.Customer.Institution.InstitutionDocuments == null
            )
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            int seqNo = 0;
            for (int i = 0; i < customerUser.Customer.Institution.InstitutionDocuments.Count; i++)
            {
                KYCDocumentViewModel? requestDocument = request.Documents.SingleOrDefault(d =>
                    d.Id == customerUser.Customer.Institution.InstitutionDocuments.ElementAt(i).Id
                );
                if (requestDocument == null)
                {
                    customerUser.Customer.Institution.InstitutionDocuments.ElementAt(i).Terminate();
                }
                else
                {
                    DocumentType documentType =
                        (
                            await docTypeRepo.GetSingleOrDefaultAsync(
                                d => d.Id == requestDocument.DocumentTypeId,
                                false,
                                cancellationToken
                            )
                        ) ?? throw new Exception("Invalid Document Type");
                    customerUser
                        .Customer.Institution.InstitutionDocuments.ElementAt(i)
                        .updateInstitutionDocument(
                            requestDocument.SeqNo ?? i,
                            documentType,
                            requestDocument.DocumentNo,
                            requestDocument.IssuedBy,
                            requestDocument.IssueDate,
                            requestDocument.File
                        );
                }
                seqNo = i;
            }
            IEnumerable<KYCDocumentViewModel> documentsToAdd = request.Documents.Where(d =>
                d.Id == null
            );
            foreach (KYCDocumentViewModel document in documentsToAdd)
            {
                customerUser.Customer.Institution.AddDocument(
                    new InstitutionDocument(
                        document.SeqNo ?? seqNo++,
                        (
                            await docTypeRepo.GetSingleOrDefaultAsync(
                                d => d.Id == document.DocumentTypeId,
                                false,
                                cancellationToken
                            )
                        )!,
                        document.DocumentNo,
                        document.IssuedBy,
                        document.IssueDate,
                        document.File
                    )
                );
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<InstitutionQueryViewModel>.SuccessResponse(
                _mapper.Map<InstitutionQueryViewModel>(customerUser.Customer.Institution),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
