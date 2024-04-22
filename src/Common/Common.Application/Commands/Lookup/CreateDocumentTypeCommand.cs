using Common.Application.Queries.Lookup;
using MediatR;

namespace Common.Application.Commands.Lookup;
public class CreateDocumentTypeCommand : IRequest<LookupViewModel>
{
    public string NameEng {  get; private set; }
    public string NameAlt { get; private set; }

    public CreateDocumentTypeCommand(string nameeng, string namealt)
    {
        NameEng = nameeng;
        NameAlt = namealt;
    }
}
