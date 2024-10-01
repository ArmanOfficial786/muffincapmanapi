namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;

public class CreatePersonAddressCommandHandler
    : IRequestHandler<CreatePersonAddressCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreatePersonAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        CreatePersonAddressCommand request,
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
                .GetAll(x => x.Id == request.Id, null, x => x.Person, x => x.Person.Addresses)
                .FirstOrDefault();

            if (userReg == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Person == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            var person = userReg.Person;
            if (request.Address.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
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
            _ = await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
