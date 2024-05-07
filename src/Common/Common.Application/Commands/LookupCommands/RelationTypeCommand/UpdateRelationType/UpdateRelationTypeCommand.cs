using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.RelationTypeCommand.UpdateRelationType;
public class UpdateRelationTypeCommand : IRequest<Response<LookupViewModel>>
{
    public Guid Id { get; init; }
    public string NameEng { get; init; }
    public string NameAlt { get; init; }

    public UpdateRelationTypeCommand(Guid id, string nameeng, string namealt)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
