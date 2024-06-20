namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommandHandler : IRequestHandler<CreatePersonContactCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(CreatePersonContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contactRepo = _unitOfWork.Repository<DirtyPersonContact>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var userRegRepo = _unitOfWork.Repository<UserRegistration>();
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var userRega = userRegRepo.GetAll().ToList();

#pragma warning disable CS8602
            var userReg = userRegRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Contacts)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Person == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            var person = userReg.Person;

            if (request.Contacts.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse();

            }
            foreach (var contact in request.Contacts)
            {
                var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == contact.CountryCode, false, cancellationToken);
                if (contact.CountryCode != null && country == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                }
                DirtyPersonContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                person.AddContact(contactDetail);
            }
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }

}
