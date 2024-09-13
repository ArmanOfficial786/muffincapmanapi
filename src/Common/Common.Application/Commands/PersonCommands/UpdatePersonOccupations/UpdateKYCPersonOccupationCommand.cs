using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonOccupations;
public record UpdateKYCPersonOccupationCommand : IRequest<Response<PersonQueryViewModel>>
{
    public List<KYCOccupationViewModel> Occupations { get; init; }
    public UpdateKYCPersonOccupationCommand(List<KYCOccupationViewModel> occupations)
    {
        Occupations = occupations;
    }
}
