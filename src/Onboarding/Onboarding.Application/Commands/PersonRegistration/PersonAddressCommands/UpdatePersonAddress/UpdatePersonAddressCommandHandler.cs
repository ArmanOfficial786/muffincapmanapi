namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.UpdatePersonAddress;
public class UpdatePersonAddressCommandHandler : IRequestHandler<UpdatePersonAddressCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdatePersonAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PersonQueryViewModel>> Handle(UpdatePersonAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyPersonAddress>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Person, x => x.Person.Addresses)
                .FirstOrDefault();

            if (userReg == null || userReg.Person == null || userReg.Person.Addresses == null)
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Address.Count == 0)
            {
                return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            foreach (var address in request.Address)
            {
                var personAddress = userReg.Person.Addresses;
                DirtyPersonAddress? personToUpdate = personAddress.FirstOrDefault(x => x.Id == address.Id);
                var country = countryRepo.GetById(address.CountryId);
                if (country == null)
                {
                    return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                }
                var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                personToUpdate.updatePersonAddress(address.AddressType, country,
                                     province, address.StateName,
                                     address.City, municipality,
                                     address.WardNo, address.AddressLine1, address.AddressLine2);
            }
            var person = userReg.Person;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<PersonQueryViewModel>(person);
            return Response<PersonQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<PersonQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
