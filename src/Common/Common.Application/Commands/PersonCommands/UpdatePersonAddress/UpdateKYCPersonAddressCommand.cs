using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonAddress;
public record UpdateKYCPersonAddressCommand : IRequest<Response<PersonQueryViewModel>>
{
    public List<KYCAddressViewModel> Address { get; init; }
    public UpdateKYCPersonAddressCommand(List<KYCAddressViewModel> address)
    {
        Address = address;
    }
}
