namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.UpdateInstitutionContact;
public class UpdateInstitutionContactCommandHandler : IRequestHandler<UpdateInstitutionContactCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateInstitutionContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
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
            var Institution = userReg.Institution;
            var InstitutionContacts = userReg.Institution.InstitutionContacts;
            var RequestIds = request.Contacts.Select(x => x.Id);
            var RemoveData = InstitutionContacts.Where(x => !RequestIds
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
                    return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                }
                if (contact.Id == null)
                {
                    DirtyInstitutionContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue,
                        country);
                    Institution.AddContact(contactDetail);
                }
                else
                {
                    var contactToUpdate = InstitutionContacts.FirstOrDefault(x => x.Id == contact.Id);

                    contactToUpdate.UpdateContact(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                }

            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.UpdatedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
