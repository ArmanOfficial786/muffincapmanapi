namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.CreateInstitutionContact;

public class CreateInstitutionContactCommandHandler : IRequestHandler<CreateInstitutionContactCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateInstitutionContactCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(CreateInstitutionContactCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var contactRepo = _unitOfWork.Repository<DirtyInstitutionContact>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var userRegRepo = _unitOfWork.Repository<UserRegistration>();
            var InstitutionRepo = _unitOfWork.Repository<DirtyInstitution>();
            var userRega = userRegRepo.GetAll().ToList();

#pragma warning disable CS8602
            var userReg = userRegRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionContacts)
                .FirstOrDefault();
            if (userReg == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Institution == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);

            var Institution = userReg.Institution;

            if (request.Contacts.Count == 0)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse();

            }
            foreach (var contact in request.Contacts)
            {
                var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == contact.CountryCode, false, cancellationToken);
                if (contact.CountryCode != null && country == null)
                {
                    return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                }
                DirtyInstitutionContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                Institution.AddContact(contactDetail);
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }

}
