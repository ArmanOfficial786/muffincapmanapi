namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionAddress;

public class UpdateKYCInstitutionAddressCommandHandler
    : IRequestHandler<UpdateKYCInstitutionAddressCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IMapper _mapper;

    public UpdateKYCInstitutionAddressCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IMapper mapper
    )
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _mapper = mapper;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(
        UpdateKYCInstitutionAddressCommand request,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var customerRepo = _unitOfWork.Repository<CustomerUser>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
            var customerId =
                _currentUserService.CustomerId ?? throw new UnauthorizedAccessException();

            var customerUser = customerRepo
                .GetAll(
                    x => x.Customer.Id == customerId,
                    null,
                    x => x.Customer.Institution!.InstitutionAddresses
                )
                .SingleOrDefault();
            if (
                customerUser == null
                || customerUser.Customer.Institution == null
                || customerUser.Customer.Institution.InstitutionAddresses == null
            )
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            for (int i = 0; i < customerUser.Customer.Institution.InstitutionAddresses.Count; i++)
            {
                KYCAddressViewModel requestAddress = request.Address.Single(a =>
                    a.Id == customerUser.Customer.Institution.InstitutionAddresses.ElementAt(i).Id
                );
                customerUser
                    .Customer.Institution.InstitutionAddresses.ElementAt(i)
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
                        await municipalityRepo.GetSingleOrDefaultAsync(
                            m => m.Id == requestAddress.MunicipalityId,
                            false,
                            cancellationToken
                        ),
                        requestAddress.WardNo,
                        requestAddress.AddressLine1,
                        requestAddress.AddressLine2
                    );
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<InstitutionQueryViewModel>.SuccessResponse(
                _mapper.Map<InstitutionQueryViewModel>(customerUser.Customer.Institution),
                Messages.UpdatedSuccessfully
            );
        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
