using Onboarding.Domain.Entities;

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
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            UserRegistration? userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Addresses)
                .FirstOrDefault();

            if (userReg == null)
                return Response<AddressQueryViewModel>.FailureResponse(Errors.NotFound);
            else if (userReg.Person == null)
                return Response<AddressQueryViewModel>.FailureResponse(Errors.NotFound);
            if (request.Address.Count > 0)
            {
                foreach (var address in request.Address)
                {

                    var country = countryRepo.GetById(address.CountryId);
                    if (country == null)
                    {
                        return Response<AddressQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    var province = provinceRepo.GetById(address.ProvinceId);
                    var municipality = municipalityRepo.GetById(address.MunicipalityId);

                    DirtyPersonAddress? entity = new(address.AddressType, country,
                                        province, address.StateName,
                                        address.City, municipality,
                                        address.WardNo, address.AddressLine1, address.AddressLine2);
                    await _unitOfWork.SaveChangesAsync();
                    var view = _mapper.Map<AddressQueryViewModel>(entity);
                    return Response<AddressQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);
                }

            } 
                return Response<AddressQueryViewModel>.FailureResponse(Errors.NotFound); 
        }
        catch (Exception ex)
        {
            return Response<AddressQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
