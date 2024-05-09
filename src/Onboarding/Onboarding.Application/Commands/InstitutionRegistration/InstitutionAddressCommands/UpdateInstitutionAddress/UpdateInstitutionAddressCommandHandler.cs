namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.UpdateInstitutionAddress;
public class UpdateInstitutionAddressCommandHandler : IRequestHandler<UpdateInstitutionAddressCommand, Response<InstitutionQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdateInstitutionAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
    }

    public async Task<Response<InstitutionQueryViewModel>> Handle(UpdateInstitutionAddressCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var addressRepo = _unitOfWork.Repository<DirtyInstitutionAddress>();
            var countryRepo = _unitOfWork.Repository<Country>();
            var provinceRepo = _unitOfWork.Repository<Province>();
            var municipalityRepo = _unitOfWork.Repository<Municipality>();
            var userRepo = _unitOfWork.Repository<UserRegistration>();
#pragma warning disable CS8602
            var userReg = userRepo
                .GetAll(x => x.SubmissionNo == request.SubmissionNo, null, x => x.Institution, x => x.Institution.InstitutionAddresses)
                .FirstOrDefault();

            if (userReg == null || userReg.Institution == null || userReg.Institution.InstitutionAddresses == null)
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);

            if (request.Address.Count == 0)
            {
                return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
            }
            var InstitutionAddress = userReg.Institution.InstitutionAddresses;
            var reqIds = request.Address.Select(x => x.Id);
            var addressToDelete = InstitutionAddress.Where(x => !reqIds
            .Contains(x.Id));
            if (addressToDelete != null)
            {
                foreach (var address in addressToDelete)
                {
                    await _sender.Send(new DeleteInstitutionAddressCommand(address.Id));
                }
            }
            foreach (var address in request.Address)
            {
                if (address.Id == null)
                {
                    var addAddress = new List<AddressViewModel>
                    {
                        new AddressViewModel(address.AddressType, address.CountryId,
                                     address.ProvinceId, address.StateName,
                                     address.City, address.MunicipalityId,
                                     address.WardNo, address.AddressLine1, address.AddressLine2)
                    };
                    await _sender.Send(new CreateInstitutionAddressCommand(request.SubmissionNo, addAddress));
                }
                else
                {

                    var country = countryRepo.GetById(address.CountryId);
                    if (country == null)
                    {
                        return Response<InstitutionQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                    var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                    var InstitutionToUpdate = InstitutionAddress.FirstOrDefault(x => x.Id == address.Id);
                    InstitutionToUpdate.updateInstitutionAddress(address.AddressType, country,
                                         province, address.StateName,
                                         address.City, municipality,
                                         address.WardNo, address.AddressLine1, address.AddressLine2);
                }
            }
            var Institution = userReg.Institution;
            await _unitOfWork.SaveChangesAsync();
            var view = _mapper.Map<InstitutionQueryViewModel>(Institution);
            return Response<InstitutionQueryViewModel>.SuccessResponse(view, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<InstitutionQueryViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
