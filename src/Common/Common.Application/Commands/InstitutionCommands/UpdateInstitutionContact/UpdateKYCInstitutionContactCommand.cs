using Common.Application.ViewModel;

namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionContact;
public record UpdateKYCInstitutionContactCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public List<KYCContactViewModel> Contacts { get; set; }
    public UpdateKYCInstitutionContactCommand(List<KYCContactViewModel> contacts)
    {
        Contacts = contacts;
    }
}
