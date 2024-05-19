using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.OccupationTypeCommand.UpdateOccupationType;
public class UpdateOccupationTypeCommand : IRequest<Response<LookupViewModel>>

{

    public Guid Id { get; init; }
    public string NameEng { get; init; }
    public string NameAlt { get; init; }

    public UpdateOccupationTypeCommand(Guid id, string nameeng, string namealt)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
