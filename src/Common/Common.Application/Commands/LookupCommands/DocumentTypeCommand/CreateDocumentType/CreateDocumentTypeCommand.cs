using Shared.Application.ViewModel.CommonViewModels;

namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;
public class CreateDocumentTypeCommand : IRequest<Response<LookupViewModel>>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }

    public CreateDocumentTypeCommand(string nameeng, string namealt)
    {
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
