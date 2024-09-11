using Common.Application.ViewModel;

namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionAddress;
public record UpdateKYCInstitutionAddressCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public List<KYCAddressViewModel> Address { get; init; }
    public UpdateKYCInstitutionAddressCommand(List<KYCAddressViewModel> address)
    {
        Address = address;
    }
}
