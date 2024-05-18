using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.CreateOccupationType;
public class CreateOccupationTypeCommand : IRequest<Response<LookupViewModel>>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }

    public CreateOccupationTypeCommand(string nameeng, string namealt)
    {
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
