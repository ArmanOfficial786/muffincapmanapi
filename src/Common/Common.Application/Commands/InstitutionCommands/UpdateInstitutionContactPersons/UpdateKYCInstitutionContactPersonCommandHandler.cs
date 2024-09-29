namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionContactPersons;

public class UpdateKYCInstitutionContactPersonCommandHandler
    : IRequestHandler<UpdateKYCInstitutionContactPersonCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCInstitutionContactPersonCommandHandler(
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
        UpdateKYCInstitutionContactPersonCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var contactPersonRepo = _unitOfWork.Repository<InstitutionContactPerson>();
            var designationRepo = _unitOfWork.Repository<InstitutionDesignation>();
            var countryRepo = _unitOfWork.Repository<Country>();

            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(
                    x => x.Customer.Id == customerId,
                    null,
                    x => x.Customer.Institution!.InstitutionContactPersons
                )
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Institution == null
                || customerUser.Customer.Institution.InstitutionContactPersons == null
            )
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (
                int i = 0;
                i < customerUser.Customer.Institution.InstitutionContactPersons.Count;
                i++
            )
            {
                KYCContactPersonViewModel? requestContactPerson = request.Persons.SingleOrDefault(
                    r =>
                        r.Id
                        == customerUser
                            .Customer.Institution.InstitutionContactPersons.ElementAt(i)
                            .Id
                );
                if (requestContactPerson == null)
                {
                    customerUser
                        .Customer.Institution.InstitutionContactPersons.ElementAt(i)
                        .Terminate();
                }
                else
                {
                    InstitutionDesignation designationType =
                        (
                            await designationRepo.GetSingleOrDefaultAsync(
                                d => d.Id == requestContactPerson.InstitutionDesignation,
                                false,
                                cancellationToken
                            )
                        ) ?? throw new Exception("Invalid Designation");
                    InstitutionContactPerson contactPerson =
                        contactPersonRepo
                            .GetAll(
                                p =>
                                    p.Id
                                    == customerUser
                                        .Customer.Institution.InstitutionContactPersons.ElementAt(i)
                                        .Id,
                                null,
                                p => p.Person,
                                p => p.Person.ContactInfos
                            )
                            .SingleOrDefault() ?? throw new Exception("Cannot find contact person");
                    contactPerson.Person.FirstName = requestContactPerson.Person.FirstName;
                    contactPerson.Person.MiddleName = requestContactPerson.Person.MiddleName;
                    contactPerson.Person.LastName = requestContactPerson.Person.LastName;
                    contactPerson.Person.Gender = requestContactPerson.Person.Gender;

                    for (int j = 0; j < contactPerson.Person.ContactInfos.Count; j++)
                    {
                        KYCContactViewModel requestContactPersonContact =
                            requestContactPerson.Person.ContactInfos?.Single(c =>
                                c.Id == contactPerson.Person.ContactInfos.ElementAt(j).Id
                            )!;
                        contactPerson
                            .Person.ContactInfos.ElementAt(j)
                            .UpdateContact(
                                requestContactPersonContact.SeqNo,
                                requestContactPersonContact.ContactType,
                                requestContactPersonContact.ContactValue,
                                await countryRepo.GetSingleOrDefaultAsync(
                                    c => c.Cd2 == requestContactPersonContact.CountryCode,
                                    false,
                                    cancellationToken
                                )
                            );
                    }

                    customerUser
                        .Customer.Institution.InstitutionContactPersons.ElementAt(i)
                        .UpdateInstitutionContactPerson(
                            requestContactPerson.SeqNo,
                            designationType
                        );
                }
            }
            IEnumerable<KYCContactPersonViewModel> contactPersonsToAdd = request.Persons.Where(o =>
                o.Id == null
            );
            foreach (KYCContactPersonViewModel contactPerson in contactPersonsToAdd)
            {
                Person newRelativePerson =
                    new(
                        contactPerson.Person.FirstName,
                        contactPerson.Person.MiddleName,
                        contactPerson.Person.LastName,
                        contactPerson.Person.Gender,
                        null,
                        contactPerson.Person.Photo,
                        null
                    );
                customerUser.Customer.Institution.AddInstitutionContactPerson(
                    new InstitutionContactPerson(
                        contactPerson.SeqNo,
                        newRelativePerson,
                        (
                            await designationRepo.GetSingleOrDefaultAsync(
                                d => d.Id == contactPerson.InstitutionDesignation,
                                false,
                                cancellationToken
                            )
                        )!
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
