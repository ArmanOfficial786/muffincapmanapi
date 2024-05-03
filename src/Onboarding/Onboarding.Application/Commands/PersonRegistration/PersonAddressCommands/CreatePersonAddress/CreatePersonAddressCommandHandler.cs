namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
public class CreatePersonAddressCommandHandler : IRequestHandler<CreatePersonAddressCommand, Response<AddressQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreatePersonAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<AddressQueryViewModel>> Handle(CreatePersonAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonAddress>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();

            var country = countryRepo.GetById(request.CountryId);
            if (country == null)
            {
                return Response<AddressQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var province = provinceRepo.GetById(request.ProvinceId);
            var municipality = municipalityRepo.GetById(request.MunicipalityId);

            DirtyPersonAddress? entity = new(request.AddressType, country,
                                province, request.StateName,
                                request.City, municipality,
                                request.WardNo, request.AddressLine1, request.AddressLine2);
            await addressRepo.InsertAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<AddressQueryViewModel>(entity);
            return Response<AddressQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<AddressQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
