using Common.Application.ViewModel;

namespace Common.Application.Commands.InstitutionCommands.UpdateInstitutionContactPersons;
public record UpdateKYCInstitutionContactPersonCommand : IRequest<Response<InstitutionQueryViewModel>>
{
    public List<KYCContactPersonViewModel> Persons { get; init; }
    public UpdateKYCInstitutionContactPersonCommand(List<KYCContactPersonViewModel> persons)
    {
        Persons = persons;
    }
}
