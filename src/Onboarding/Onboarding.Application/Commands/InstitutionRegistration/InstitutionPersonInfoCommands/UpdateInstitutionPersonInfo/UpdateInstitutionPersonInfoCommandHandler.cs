namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionPersonInfoCommands.UpdateInstitutionPersonInfo;
public class UpdateInstitutionPersonInfoCommandHandler : IRequestHandler<UpdateInstitutionPersonInfoCommand, Response<InstitutionQueryViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdateInstitutionPersonInfoCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateInstitutionPersonInfoCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var institutionContactPersonRepo = _unitOfWork.Repository<DirtyInstitutionContactPerson>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var instDesignationRepo = _unitOfWork.Repository<InstitutionDesignation>();
            var occupationTypeRepo = _unitOfWork.Repository<OccupationType>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionContactPersons
                , x => x.Person.Addresses, x => x.Person.Contacts)
                .FirstOrDefault();
            if (userReg == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            var institution = userReg.Institution;
            var institutionPerson = userReg.Institution.InstitutionContactPersons;
            var requestIds = request.Persons.Select(x => x.Id);
            var personToDelete = institutionPerson.Where(x => !requestIds.Contains(x.Id)).ToList();
            if (personToDelete != null)
            {
                foreach (var person in personToDelete)
                {
                    institution.RemoveInstitutionContactPerson(person);
                }
            }
            foreach (var p in request.Persons)
            {
                var personToadd = p.Person;
                if (p.Id == null)
                {
                    var instDesignation = instDesignationRepo.GetById(p.InstitutionDesignation);
                    if (instDesignation == null)
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidInstitution);
                    DirtyPerson? AddPerson = new(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                       personToadd.Gender, personToadd.Dob, personToadd.Photo,
                       personToadd.Boid);
                    institution.AddContactPersonInfo(p.SeqNo, AddPerson, instDesignation);
                    foreach (var address in personToadd.Addresses)
                    {
                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == address.CountryCode);
                        if (country == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidCountry);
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
                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == contact.CountryCode);
                        DirtyPersonContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                        AddPerson.AddContact(contactDetail);
                    }
                    //documents
                    foreach (var document in personToadd.Documents)
                    {

                        var documentType = documentRepo.GetById(document.DocumentTypeId);
                        if (documentType == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                        }
                        DirtyPersonDocument? documentDetail = new(document.DocumentNo,
                                            document.IssuedBy, document.IssueDate, document.File, documentType);
                        AddPerson.AddDocument(documentDetail);
                    }
                    //occupation
                    foreach (var occupation in personToadd.Occupations)
                    {

                        var occupationType = occupationTypeRepo.GetById(occupation.OccupationTypeId);
                        if (occupationType == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidOccupation);
                        }
                        DirtyPersonOccupation? occupationDetail = new(0, occupation.AnnualIncome, occupationType);
                        AddPerson.AddOccupation(occupationDetail);
                    }
                }
                else
                {
                    var personToUpdate = institutionContactPersonRepo
                        .GetAll(x => x.Id == p.Id, null, per => per.Person, per => per.Person.Documents
                        , per => per.Person.Addresses, per => per.Person.Contacts, per => per.Person.Occupations)
                        .ToList();
                    var personTo = personToUpdate.FirstOrDefault(x => x.Id == p.Id);
                    var instDesignation = instDesignationRepo.GetById(p.InstitutionDesignation);
                    if (instDesignation == null || personToUpdate == null)
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    personTo.UpdateInstitutionContactPerson(p.SeqNo, instDesignation);
                    personTo.Person.UpdatePerson(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                       personToadd.Gender, personToadd.Dob, personToadd.Photo,
                    personToadd.Boid);
                    foreach (var address in personToadd.Addresses)
                    {
                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == address.CountryCode);
                        if (country == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                        }
                        var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                        var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                        if (address.Id == null)
                        {
                            DirtyPersonAddress? addressDetail = new(address.AddressType, country,
                                       province, address.StateName,
                                       address.City, municipality,
                                       address.WardNo, address.AddressLine1, address.AddressLine2);
                            personTo.Person.AddAddresses(addressDetail);
                        }

                        var instPersonAddress = personTo.Person.Addresses.FirstOrDefault(x => x.Id == address.Id);
                        if (instPersonAddress == null)
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                        instPersonAddress.updatePersonAddress(address.AddressType, country,
                                            province, address.StateName,
                                            address.City, municipality,
                                            address.WardNo, address.AddressLine1, address.AddressLine2);

                    }
                    foreach (var contact in personToadd.ContactInfos)
                    {

                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == contact.CountryCode);
                        if (contact.CountryCode != null && country == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                        }
                        if (contact.Id == null)
                        {
                            DirtyPersonContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                            personTo.Person.AddContact(contactDetail);
                        }
                        var instPersonContact = personTo.Person.Contacts.FirstOrDefault(x => x.Id == contact.Id);
                        if (instPersonContact == null)
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                        instPersonContact.UpdateContact(contact.SeqNo, contact.ContactType, contact.ContactValue, country);

                    }
                    foreach (var document in personToadd.Documents)
                    {

                        var documentTyp = documentRepo.GetById(document.DocumentTypeId);
                        if (documentTyp == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                        }
                        if (document.Id == null)
                        {
                            DirtyPersonDocument? documentDetail = new(document.DocumentNo,
                                       document.IssuedBy, document.IssueDate, document.File, documentTyp);
                            personTo.Person.AddDocument(documentDetail);
                        }
                        var instPersonDoc = personTo.Person.Documents.FirstOrDefault(x => x.Id == document.Id);
                        if (instPersonDoc == null)
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                        instPersonDoc.UpdatePersonDocument(document.DocumentNo, document.IssuedBy, document.IssueDate,
                        document.File, documentTyp);

                    }
                    foreach (var occupation in personToadd.Occupations)
                    {

                        var occupationTyp = occupationTypeRepo.GetById(occupation.OccupationTypeId);
                        if (occupationTyp == null)
                        {
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.InvalidOccupation);
                        }
                        if (occupation.Id == null)
                        {
                            DirtyPersonOccupation? occupationDetail = new(0, occupation.AnnualIncome, occupationTyp);
                            personTo.Person.AddOccupation(occupationDetail);
                        }
                        var instPersonOccupation = personTo.Person.Occupations.FirstOrDefault(x => x.Id == occupation.Id);
                        if (instPersonOccupation == null)
                            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                        instPersonOccupation.UpdatePersonOccupation(0, occupation.AnnualIncome, occupationTyp);

                    }
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var viewModel = _mapper.Map<InstitutionQueryViewModel>(institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(viewModel, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
