namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.CreateInstitutionPersonInfo;
public class CreateInstitutionContactPersonInfoCommandHandler : IRequestHandler<CreateInstitutionContactPersonInfoCommand, Response<InstitutionQueryViewModel>>
{


    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateInstitutionContactPersonInfoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(CreateInstitutionContactPersonInfoCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var personRepo = _unitOfWork.Repository<DirtyPerson>();
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var institutionDesRepo = _unitOfWork.Repository<InstitutionDesignation>();
            var occupationTypeRepo = _unitOfWork.Repository<OccupationType>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionContactPersons)
                .FirstOrDefault();
            if (userReg == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            var institution = userReg.Institution;
            var person = userReg.Person;
            foreach (var p in request.Persons)
            {
                var personToadd = p.Person;
                DirtyPerson? AddPerson = new(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                    personToadd.Gender, personToadd.Dob, personToadd.Photo,
                    personToadd.Boid);
                var InstitutinDesignation = institutionDesRepo.GetById(p.InstitutionDesignation);
                if (InstitutinDesignation == null || institution == null)
                    return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                institution.AddContactPersonInfo(p.SeqNo, AddPerson, InstitutinDesignation);
                //Address
                foreach (var address in personToadd.Addresses)
                {
                    var country = countryRepo.GetById(address.CountryId);
                    if (country == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                    var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);

                    DirtyPersonAddress? addressDetail = new(address.AddressType, country,
                                        province, address.StateName,
                                        address.City, municipality,
                                        address.WardNo, address.AddressLine1, address.AddressLine2);
                    AddPerson.AddAddresses(addressDetail);
                }
                //contacts
                foreach (var contact in personToadd.ContactInfos)
                {
                    var country = countryRepo.GetById(contact.CountryId);
                    if (country == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    DirtyPersonContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                    AddPerson.AddContact(contactDetail);
                }
                //documents
                foreach (var document in personToadd.Documents)
                {

                    var documentType = documentRepo.GetById(document.DocumentTypeId);
                    if (documentType == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    DirtyPersonDocument? documentDetail = new(document.DocumentNo,
                                        document.IssuedBy, null, document.File, documentType);
                    AddPerson.AddDocument(documentDetail);
                }
                //occupation
                foreach (var occupation in personToadd.Occupations)
                {
                    var occupationType = occupationTypeRepo.GetById(occupation.OccupationTypeId);
                    if (occupationType == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    DirtyPersonOccupation occupationDetail = new(0, occupation.AnnualIncome, null, null, occupationType);
                    AddPerson.AddOccupation(occupationDetail);
                }
                //relative of relative

                foreach (var relative in personToadd.Relatives)
                {
                    //var relativePerson = new List<InstitutionPersonModel>
                    //{
                    //    new InstitutionPersonModel(relative.)
                    //};
                }
            }
            await _unitOfWork.SaveChangesAsync();
            var viewModel = _mapper.Map<InstitutionQueryViewModel>(institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(viewModel, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
