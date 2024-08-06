namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.UpdateRelative;
public class UpdateRelativeCommandHandler : IRequestHandler<UpdateRelativeCommand, Response<PersonQueryViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdateRelativeCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdateRelativeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<UserRegistration>();
            var relativeRepo = _unitOfWork.Repository<DirtyPersonRelative>();
            var documentRepo = _unitOfWork.Repository<DocumentType>();
            var relationTypeRepo = _unitOfWork.Repository<RelationType>();
            var occupationTypeRepo = _unitOfWork.Repository<OccupationType>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Relatives
                , x => x.Person.Documents, x => x.Person.Addresses, x => x.Person.Contacts)
                .FirstOrDefault();
            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;
            var personRelatives = userReg.Person.Relatives;
            var requestIds = request.Relatives.Select(x => x.Id);
            var relativesToDelete = personRelatives.Where(x => !requestIds.Contains(x.Id)).ToList();
            if (relativesToDelete != null)
            {
                foreach (var relative in relativesToDelete)
                {
                    person.RemoveRelative(relative);
                }
            }
            foreach (var p in request.Relatives)
            {
                var personToadd = p.Person;
                if (p.Id == null)
                {
                    var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                    if (relationType == null)
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    DirtyPerson? AddPerson = new(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                       personToadd.Gender, personToadd.Dob, personToadd.Photo,
                       personToadd.Boid);
                    person.AddRelative(AddPerson, relationType, p.Nominee);
                    foreach (var address in personToadd.Addresses)
                    {
                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == address.CountryCode);
                        if (country == null)
                        {
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidCountry);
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
                        if (contact.CountryCode != null && country == null)
                        {
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidCountry);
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
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidDocument);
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
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                        }
                        DirtyPersonOccupation? occupationDetail = new(0, occupation.AnnualIncome, occupationType);
                        AddPerson.AddOccupation(occupationDetail);
                    }
                }
                else
                {
                    var relativeToUpdate = relativeRepo
                        .GetAll(x => x.Id == p.Id, null, rel => rel.Relative, rel => rel.Relative.Documents
                        , rel => rel.Relative.Addresses, rel => rel.Relative.Contacts, rel => rel.Relative.Occupations)
                        .ToList();
                    var relativeTo = relativeToUpdate.FirstOrDefault(x => x.Id == p.Id);
                    var relationType = relationTypeRepo.GetById(p.RelationTypeId);
                    if (relationType == null || relativeToUpdate == null)
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    relativeTo.UpdatePersonRelative(relationType, p.Nominee);
                    relativeTo.Relative.UpdatePerson(personToadd.FirstName, personToadd.MiddleName, personToadd.LastName,
                       personToadd.Gender, personToadd.Dob, personToadd.Photo,
                    personToadd.Boid);
                    foreach (var address in personToadd.Addresses)
                    {
                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == address.CountryCode);
                        if (country == null)
                        {
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                        }
                        var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                        var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                        if (address.Id == null)
                        {
                            DirtyPersonAddress? addressDetail = new(address.AddressType, country,
                                       province, address.StateName,
                                       address.City, municipality,
                                       address.WardNo, address.AddressLine1, address.AddressLine2);
                            relativeTo.Relative.AddAddresses(addressDetail);
                        }

                        var relAddress = relativeTo.Relative.Addresses.FirstOrDefault(x => x.Id == address.Id);
                        relAddress.updatePersonAddress(address.AddressType, country,
                                            province, address.StateName,
                                            address.City, municipality,
                                            address.WardNo, address.AddressLine1, address.AddressLine2);

                    }
                    foreach (var contact in personToadd.ContactInfos)
                    {

                        var country = await countryRepo.GetSingleOrDefaultAsync(x => x.Cd2 == contact.CountryCode);
                        if (contact.CountryCode != null && country == null)
                        {
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                        }
                        if (contact.Id == null)
                        {
                            DirtyPersonContact? contactDetail = new(contact.SeqNo, contact.ContactType, contact.ContactValue, country);
                            relativeTo.Relative.AddContact(contactDetail);
                        }
                        var relAddress = relativeTo.Relative.Contacts.FirstOrDefault(x => x.Id == contact.Id);
                        relAddress.UpdateContact(contact.SeqNo, contact.ContactType, contact.ContactValue, country);

                    }
                    foreach (var document in personToadd.Documents)
                    {

                        var documentTyp = documentRepo.GetById(document.DocumentTypeId);
                        if (documentTyp == null)
                        {
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidDocument);
                        }
                        if (document.Id == null)
                        {
                            DirtyPersonDocument? documentDetail = new(document.DocumentNo,
                                       document.IssuedBy, document.IssueDate, document.File, documentTyp);
                            relativeTo.Relative.AddDocument(documentDetail);
                        }
                        var relAddress = relativeTo.Relative.Documents.FirstOrDefault(x => x.Id == document.Id);
                        relAddress.UpdatePersonDocument(document.DocumentNo, document.IssuedBy, document.IssueDate,
                        document.File, documentTyp);

                    }
                    foreach (var occupation in personToadd.Occupations)
                    {

                        var occupationTyp = occupationTypeRepo.GetById(occupation.OccupationTypeId);
                        if (occupationTyp == null)
                        {
                            return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidOccupation);
                        }
                        if (occupation.Id == null)
                        {
                            DirtyPersonOccupation? occupationDetail = new(0, occupation.AnnualIncome, occupationTyp);
                            relativeTo.Relative.AddOccupation(occupationDetail);
                        }
                        var relAddress = relativeTo.Relative.Occupations.FirstOrDefault(x => x.Id == occupation.Id);
                        relAddress.UpdatePersonOccupation(0, occupation.AnnualIncome, occupationTyp);

                    }
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var viewModel = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(viewModel, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
