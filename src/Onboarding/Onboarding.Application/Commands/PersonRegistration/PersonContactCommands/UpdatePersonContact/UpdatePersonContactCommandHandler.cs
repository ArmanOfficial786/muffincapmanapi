using Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
using Shared.Domain.Entities.CommonEntities;
using Shared.Domain.Enums;

namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.UpdatePersonContact;
public class UpdatePersonContactCommandHandler : IRequestHandler<UpdatePersonContactCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdatePersonContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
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
            var personContacts = userReg.Person.Contacts;
            var RequestIds = request.Contacts.Select(x => x.Id);
            var RemoveData = personContacts.Where(x => !RequestIds
            .Contains(x.Id))
            .ToArray();
            foreach (var deleteContact in RemoveData)
            {
                Guid delId = deleteContact.Id;
                await _sender.Send(new DeletePersonContactCommand(delId));
            }

            foreach (var contact in request.Contacts)
            {
                if (contact.Id == null)
                { 
                    var newContact = new List<PersonContactModel>
                    {
                        new PersonContactModel(contact.SeqNo, contact.ContactType, contact.ContactValue, contact.CountryId)
                    };

                    await _sender.Send(new CreatePersonContactCommand(request.SubmissionNo, newContact));
                }

                DirtyPersonContact? contactToUpdate = personContacts.FirstOrDefault(x => x.Id == contact.Id);
                var country = countryRepo.GetById(contact.CountryId);
                if (contactToUpdate == null || country == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                }

                contactToUpdate.UpdateContact(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
            }
            var person = userReg.Person;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
