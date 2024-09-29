namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionContact;

public class UpdateKYCInstitutionContactCommandHandler
    : IRequestHandler<UpdateKYCInstitutionContactCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCInstitutionContactCommandHandler(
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
        UpdateKYCInstitutionContactCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var countryRepo = _unitOfWork.Repository<Country>();

            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(
                    x => x.Customer.Id == customerId,
                    null,
                    x => x.Customer.Institution!.InstitutionContacts
                )
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Institution == null
                || customerUser.Customer.Institution.InstitutionContacts == null
            )
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Institution.InstitutionContacts.Count; i++)
            {
                KYCContactViewModel? requestContact = request.Contacts.SingleOrDefault(c =>
                    c.Id == customerUser.Customer.Institution.InstitutionContacts.ElementAt(i).Id
                );
                if (requestContact == null)
                {
                    customerUser.Customer.Institution.InstitutionContacts.ElementAt(i).Terminate();
                }
                else
                {
                    customerUser
                        .Customer.Institution.InstitutionContacts.ElementAt(i)
                        .UpdateContact(
                            requestContact.SeqNo,
                            requestContact.ContactType,
                            requestContact.ContactValue,
                            await countryRepo.GetSingleOrDefaultAsync(
                                c => c.Cd2 == requestContact.CountryCode,
                                false,
                                cancellationToken
                            )
                        );
                }
            }
            IEnumerable<KYCContactViewModel> contactsToAdd = request.Contacts.Where(c =>
                c.Id == null
            );
            foreach (KYCContactViewModel contact in contactsToAdd)
            {
                customerUser.Customer.Institution.AddContact(
                    new InstitutionContact(
                        contact.SeqNo,
                        contact.ContactType,
                        contact.ContactValue,
                        await countryRepo.GetSingleOrDefaultAsync(
                            c => c.Cd2 == contact.CountryCode,
                            false,
                            cancellationToken
                        )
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
