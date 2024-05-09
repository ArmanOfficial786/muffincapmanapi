namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.UpdateInstitutionContact;
public class UpdateInstitutionContactCommandHandler : IRequestHandler<UpdateInstitutionContactCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdateInstitutionContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateInstitutionContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contactRepo = _unitOfWork.Repository<DirtyInstitutionContact>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionContacts)
                .FirstOrDefault();

            if (userReg == null || userReg.Institution == null || userReg.Institution.InstitutionContacts == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Contacts.Count == 0)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var InstitutionContacts = userReg.Institution.InstitutionContacts;
            var RequestIds = request.Contacts.Select(x => x.Id);
            var RemoveData = InstitutionContacts.Where(x => !RequestIds
            .Contains(x.Id))
            .ToArray();
            foreach (var deleteContact in RemoveData)
            {
                var delId = deleteContact.Id;
                await _sender.Send(new DeleteInstitutionContactCommand(delId));
            }

            foreach (var contact in request.Contacts)
            {
                if (contact.Id == null)
                {
                    var newContact = new List<ContactViewModel>
                    {
                        new ContactViewModel(contact.SeqNo, contact.ContactType, contact.ContactValue, contact.CountryId)
                    };

                    await _sender.Send(new CreateInstitutionContactCommand(request.SubmissionNo, newContact));
                }
                else
                {
                    var contactToUpdate = InstitutionContacts.FirstOrDefault(x => x.Id == contact.Id);
                    var country = countryRepo.GetById(contact.CountryId);
                    if (contactToUpdate == null || country == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }

                    contactToUpdate.UpdateContact(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                }

            }
            var Institution = userReg.Institution;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
