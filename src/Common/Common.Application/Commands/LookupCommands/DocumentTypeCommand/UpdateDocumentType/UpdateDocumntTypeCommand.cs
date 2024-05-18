using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;
public class UpdateDocumntTypeCommand : IRequest<Response<LookupViewModel>>
{
    public Guid Id { get; init; }
    public string NameEng { get; init; }
    public string NameAlt { get; init; }

    public UpdateDocumntTypeCommand(Guid id, string nameeng, string namealt)
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
    }

}
