using Onboarding.Domain.Entities;

namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
public class CreatePersonContactCommandHandler : IRequestHandler<CreatePersonContactCommand, Response<ContactQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<ContactQueryViewModel>> Handle(CreatePersonContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contactRepo = _unitOfWork.Repository<DirtyPersonContact>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var userRegRepo = _unitOfWork.Repository<UserRegistration>();
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var userRega = userRegRepo.GetAll().ToList();

            #pragma warning disable CS8602
            UserRegistration? userReg = userRegRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Contacts)
                .FirstOrDefault();
            if (userReg == null)
                return Response<ContactQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Person == null)
                return Response<ContactQueryViewModel>.FailureResponse(Errors.NotFound);

            DirtyPerson person = userReg.Person;

            if (request.Contacts.Count > 0)
            {
                foreach (var contact in request.Contacts)
                {
                    var country = countryRepo.GetById(contact.CountryId);
                    if (country == null)
                    {
                        return Response<ContactQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    DirtyPersonContact? entity = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                    person.AddContact(entity);
                    // await contactRepo.InsertAsync(entity);
                    await _unitOfWork.SaveChangesAsync();
                    ContactQueryViewModel view = _mapper.Map<ContactQueryViewModel>(entity);
                    return Response<ContactQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);
                }
            }
            return Response<ContactQueryViewModel>.FailureResponse();

        }
        catch (Exception ex)
        {
            return Response<ContactQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }

}
