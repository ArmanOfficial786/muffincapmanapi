using Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
using Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.DeletePersonAddress;

namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.UpdatePersonAddress;
public class UpdatePersonAddressCommandHandler : IRequestHandler<UpdatePersonAddressCommand, Response<PersonQueryViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    public UpdatePersonAddressCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ISender sender)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _sender = sender;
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
            var personAddress = userReg.Person.Addresses;
            var reqIds = request.Address.Select(x => x.Id);
            var addressToDelete = personAddress.Where(x => !reqIds
            .Contains(x.Id));
            if (addressToDelete != null)
            {
                foreach (var address in addressToDelete)
                {
                    await _sender.Send(new DeletePersonAddressCommand(address.Id));
                }
            }
            foreach (var address in request.Address)
            {
                if (address.Id == null)
                {
                    var addAddress = new List<PersonAddressModel>
                    {
                        new PersonAddressModel(address.AddressType, address.CountryId,
                                     address.ProvinceId, address.StateName,
                                     address.City, address.MunicipalityId,
                                     address.WardNo, address.AddressLine1, address.AddressLine2)
                    };
                    await _sender.Send(new CreatePersonAddressCommand(request.SubmissionNo, addAddress));
                }
                else
                {

                    var country = countryRepo.GetById(address.CountryId);
                    if (country == null)
                    {
                        return Response<PersonQueryViewModel>.FailureResponse(Errors.NotFound);
                    }
                    var province = provinceRepo.GetById(address.ProvinceId ?? 0);
                    var municipality = municipalityRepo.GetById(address.MunicipalityId ?? 0);
                    var personToUpdate = personAddress.FirstOrDefault(x => x.Id == address.Id);
                    personToUpdate.updatePersonAddress(address.AddressType, country,
                                         province, address.StateName,
                                         address.City, municipality,
                                         address.WardNo, address.AddressLine1, address.AddressLine2);
                }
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
