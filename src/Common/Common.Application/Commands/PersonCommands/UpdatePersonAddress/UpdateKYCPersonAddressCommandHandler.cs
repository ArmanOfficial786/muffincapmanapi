namespace Common.Application.Commands.PersonCommands.UpdatePersonAddress;

public class UpdateKYCPersonAddressCommandHandler
    : IRequestHandler<UpdateKYCPersonAddressCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCPersonAddressCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(
        UpdateKYCPersonAddressCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();

            // PERF: Remove these and directly assign the Id instead
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var districtRepo = _unitOfWork.Repository<District>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
            var wardRepo = _unitOfWork.Repository<Ward>();
            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(x => x.Customer.Id == customerId, null, x => x.Customer.Person!.Addresses)
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Person == null
                || customerUser.Customer.Person.Addresses == null
            )
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Person.Addresses.Count; i++)
            {
                KYCAddressViewModel requestAddress = request.Address.Single(a =>
                    a.Id == customerUser.Customer.Person.Addresses.ElementAt(i).Id
                );
                var ward = await wardRepo.GetSingleOrDefaultAsync(w =>
                    w.Id == requestAddress.WardId
                );
                customerUser
                    .Customer.Person.Addresses.ElementAt(i)
                    .UpdateAddress(
                        requestAddress.AddressType,
                        (
                            await countryRepo.GetSingleOrDefaultAsync(
                                c => c.Cd2 == requestAddress.CountryCode,
                                false,
                                cancellationToken
                            )
                        )!,
                        await provinceRepo.GetSingleOrDefaultAsync(
                            p => p.Id == requestAddress.ProvinceId,
                            false,
                            cancellationToken
                        ),
                        requestAddress.StateName,
                        requestAddress.City,
                        await districtRepo.GetSingleOrDefaultAsync(
                            m => m.Id == requestAddress.DistrictId,
                            false,
                            cancellationToken
                        ),
                        await municipalityRepo.GetSingleOrDefaultAsync(
                            m => m.Id == requestAddress.MunicipalityId,
                            false,
                            cancellationToken
                        ),
                        ward,
                        requestAddress.AddressLine1,
                        requestAddress.AddressLine2
                    );
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<PersonQueryViewModel>.SuccessResponse(
                _mapper.Map<PersonQueryViewModel>(customerUser.Customer.Person),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
