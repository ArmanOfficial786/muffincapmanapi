using Common.Application.ViewModel;
using MediatR;

namespace Common.Application.Commands.LookupCommands.CreateDocumentType;
public class CreateDocumentTypeCommand : IRequest<LookupViewModel>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }

    public CreateDocumentTypeCommand(string nameeng, string namealt)
    {
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
