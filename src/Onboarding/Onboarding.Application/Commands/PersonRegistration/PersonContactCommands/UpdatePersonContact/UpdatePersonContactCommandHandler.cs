namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.UpdatePersonContact;
public class UpdatePersonContactCommandHandler : IRequestHandler<UpdatePersonContactCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdatePersonContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatePersonContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contactRepo = _unitOfWork.Repository<DirtyPersonContact>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Contacts)
                .FirstOrDefault();

            if (userReg == null || userReg.Person == null || userReg.Person.Contacts == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Contacts.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var person = userReg.Person;
            var personContacts = userReg.Person.Contacts;
            var RequestIds = request.Contacts.Select(x => x.Id);
            var RemoveData = personContacts.Where(x => !RequestIds
            .Contains(x.Id))
            .ToArray();
            foreach (var Contact in RemoveData)
            {
                var deleteContact = contactRepo.GetById(Contact.Id);
                deleteContact.Terminate();
            }

            foreach (var contact in request.Contacts)
            {
                var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == contact.CountryCode, false, cancellationToken);
                if (contact.CountryCode != null && country == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                }
                if (contact.Id == null)
                {
                    DirtyPersonContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue,
                        country);
                    person.AddContact(contactDetail);
                }
                else
                {
                    var contactToUpdate = personContacts.FirstOrDefault(x => x.Id == contact.Id);

                    contactToUpdate.UpdateContact(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                }

            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
