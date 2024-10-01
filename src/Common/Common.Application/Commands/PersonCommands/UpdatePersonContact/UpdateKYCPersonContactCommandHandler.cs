namespace Common.Application.Commands.PersonCommands.UpdatePersonContact;

public class UpdateKYCPersonContactCommandHandler
    : IRequestHandler<UpdateKYCPersonContactCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCPersonContactCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        UpdateKYCPersonContactCommand request,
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
                    x => x.Customer.Person!.ContactInfos
                )
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Person == null
                || customerUser.Customer.Person.ContactInfos == null
            )
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Person.ContactInfos.Count; i++)
            {
                KYCContactViewModel? requestContact = request.Contacts.SingleOrDefault(c =>
                    c.Id == customerUser.Customer.Person.ContactInfos.ElementAt(i).Id
                );
                if (requestContact == null)
                {
                    customerUser.Customer.Person.ContactInfos.ElementAt(i).Terminate();
                }
                else
                {
                    customerUser
                        .Customer.Person.ContactInfos.ElementAt(i)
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
                customerUser.Customer.Person.AddContact(
                    new PersonContact(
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
            return Response<PersonQueryViewModel>.SuccessResponse(
                _mapper.Map<PersonQueryViewModel>(customerUser.Customer.Person),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
