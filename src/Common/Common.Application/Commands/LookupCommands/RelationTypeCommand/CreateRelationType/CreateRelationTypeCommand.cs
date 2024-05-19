using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.CreateRelationType;
public class CreateRelationTypeCommand : IRequest<Response<LookupViewModel>>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }

    public CreateRelationTypeCommand(string nameeng, string namealt)
    {
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
