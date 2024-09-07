
using Common.Application.ViewModel;

namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionContactPersons;
public class UpdateKYCInstitutionContactPersonCommandHandler : IRequestHandler<UpdateKYCInstitutionContactPersonCommand, Response<InstitutionQueryViewModel>>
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
    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateKYCInstitutionContactPersonCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var personRepo = _unitOfWork.Repository<Person>();
            var designationRepo = _unitOfWork.Repository<InstitutionDesignation>();
            var countryRepo = _unitOfWork.Repository<Country>();

            var customerId = _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Institution!.InstitutionContactPersons)
                .SingleOrDefault();
            if (customerUser == null || customerUser.Customer.Institution == null || customerUser.Customer.Institution.InstitutionContactPersons == null)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Institution.InstitutionContactPersons.Count; i++)
            {
                KYCContactPersonViewModel? requestContactPerson = request.Persons.SingleOrDefault(r => r.Id == customerUser.Customer.Institution.InstitutionContactPersons.ElementAt(i).Id);
                if (requestContactPerson == null)
                {
                    customerUser.Customer.Institution.InstitutionContactPersons.ElementAt(i).Terminate();
                }
                else
                {
                    InstitutionDesignation designationTyp = (await designationRepo.GetSingleOrDefaultAsync(d => d.Id == requestContactPerson.InstitutionDesignation, false, cancellationToken))
                                                    ?? throw new Exception("Invalid Designation");
                    Person contactPerson = personRepo
                                                    .GetAll(p => p.Id == customerUser.Customer.Institution.InstitutionContactPersons.ElementAt(i).Person.Id, null, p => p.ContactInfos)
                                                    .SingleOrDefault()
                                            ?? throw new Exception("Cannot find contact person");
                    contactPerson.FirstName = requestContactPerson.Person.FirstName;
                    contactPerson.MiddleName = requestContactPerson.Person.MiddleName;
                    contactPerson.LastName = requestContactPerson.Person.LastName;
                    contactPerson.Gender = requestContactPerson.Person.Gender;

                    for (int j = 0; j < contactPerson.ContactInfos.Count; j++)
                    {
                        KYCContactViewModel requestContactPersonContact = requestContactPerson.Person.ContactInfos.Single(c => c.Id == contactPerson.ContactInfos.ElementAt(j).Id);
                        contactPerson.ContactInfos
                            .ElementAt(j)
                            .UpdateContact(
                                requestContactPersonContact.SeqNo,
                                requestContactPersonContact.ContactType,
                                requestContactPersonContact.ContactValue,
                                await countryRepo.GetSingleOrDefaultAsync(c => c.Cd2 == requestContactPersonContact.CountryCode, false, cancellationToken)
                            );

                    }
                }
            }
            IEnumerable<KYCContactPersonViewModel> contactPersonsToAdd = request.Persons.Where(o => o.Id == null);
            foreach (KYCContactPersonViewModel contactPerson in contactPersonsToAdd)
            {
                Person newRelativePerson = new(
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
                        (await designationRepo.GetSingleOrDefaultAsync(d => d.Id == contactPerson.InstitutionDesignation, false, cancellationToken))!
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
