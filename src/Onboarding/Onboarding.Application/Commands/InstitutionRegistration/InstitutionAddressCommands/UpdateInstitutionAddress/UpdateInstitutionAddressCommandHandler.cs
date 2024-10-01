namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.UpdateInstitutionAddress;

public class UpdateInstitutionAddressCommandHandler
    : IRequestHandler<UpdateInstitutionAddressCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateInstitutionAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(
        UpdateInstitutionAddressCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyInstitutionAddress>();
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
                    x => x.Institution,
                    x => x.Institution.InstitutionAddresses
                )
                .FirstOrDefault();

            if (
                userReg == null
                || userReg.Institution == null
                || userReg.Institution.InstitutionAddresses == null
            )
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Address.Count == 0)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var Institution = userReg.Institution;
            var InstitutionAddress = userReg.Institution.InstitutionAddresses;
            var reqIds = request.Address.Select(x => x.Id);
            var addressToDelete = InstitutionAddress.Where(x => !reqIds.Contains(x.Id));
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
                    return Response<InstitutionQueryViewModel>.FailureResponse(
                        Errors.InvalidCountry
                    );
                }
                var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                var district = districtRepo.GetById(address.DistrictId ?? 0);
                var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                var ward = wardRepo.GetById(address.WardId ?? 0);
                if (address.Id == null)
                {
                    DirtyInstitutionAddress? addressDetail =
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
                    Institution.AddAddress(addressDetail);
                }
                else
                {
                    var InstitutionToUpdate = InstitutionAddress.FirstOrDefault(x =>
                        x.Id == address.Id
                    );
                    InstitutionToUpdate.updateInstitutionAddress(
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
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(
                view,
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
