using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonContact;
public record UpdateKYCPersonContactCommand : IRequest<Response<PersonQueryViewModel>>
{
    public List<KYCContactViewModel> Contacts { get; set; }
    public UpdateKYCPersonContactCommand(List<KYCContactViewModel> contacts)
    {
        Contacts = contacts;
    }
}
