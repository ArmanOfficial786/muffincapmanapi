using Common.Application.ViewModel;

namespace Common.Application.Commands.PersonCommands.UpdatePersonRelatives;
public record UpdateKYCPersonRelativesCommand : IRequest<Response<PersonQueryViewModel>>
{
    public List<KYCRelativeViewModel> Relatives { get; init; }
    public UpdateKYCPersonRelativesCommand(List<KYCRelativeViewModel> relatives)
    {
        Relatives = relatives;
    }
}
