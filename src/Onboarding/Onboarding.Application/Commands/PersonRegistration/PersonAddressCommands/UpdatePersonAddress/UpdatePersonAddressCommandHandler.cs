namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.UpdatePersonAddress;

public class UpdatePersonAddressCommandHandler
    : IRequestHandler<UpdatePersonAddressCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdatePersonAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        UpdatePersonAddressCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonAddress>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var districtRepo = _unitOfWork.Repository<District>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
            var wardRepo = _unitOfWork.Repository<Ward>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(
                    x => x.Id == request.Id,
                    null,
                    x => x.Person,
                    x => x.Person.Addresses,
                    x => x.Person.Documents
                )
                .FirstOrDefault();
            if (userReg == null || userReg.Person == null || userReg.Person.Addresses == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Address.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var person = userReg.Person;
            var personAddress = userReg.Person.Addresses;
            var reqIds = request.Address.Select(x => x.Id);
            var addressToDelete = personAddress.Where(x => !reqIds.Contains(x.Id));
            if (addressToDelete != null)
            {
                foreach (var address in addressToDelete)
                {
                    var deleteAddress = addressRepo.GetById(address.Id);
                    deleteAddress.Terminate();
                }
            }
            foreach (var address in request.Address)
            {
                var country = await countryRepo.GetSingleOrDefaultAsync(
                    x => x.Cd2 == address.CountryCode,
                    false,
                    cancellationToken
                );
                if (country == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.InvalidCountry);
                }
                var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                var district = districtRepo.GetById(address.DistrictId ?? 0);
                var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                var ward = wardRepo.GetById(address.WardId ?? 0);

                if (person == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                }
                if (address.Id == null)
                {
                    DirtyPersonAddress? addressDetail =
                        new(
                            address.AddressType,
                            country,
                            province,
                            address.StateName,
                            address.City,
                            district,
                            municipality,
                            ward,
                            address.AddressLine1,
                            address.AddressLine2
                        );
                    person.AddAddresses(addressDetail);
                }
                else
                {
                    var personToUpdate = personAddress.FirstOrDefault(x => x.Id == address.Id);
                    personToUpdate.updatePersonAddress(
                        address.AddressType,
                        country,
                        province,
                        address.StateName,
                        address.City,
                        district,
                        municipality,
                        ward,
                        address.AddressLine1,
                        address.AddressLine2
                    );
                }
            }
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(
                view,
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
