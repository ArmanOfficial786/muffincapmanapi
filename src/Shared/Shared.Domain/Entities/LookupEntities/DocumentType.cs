using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public class DocumentType : BaseLookup
{
    public DocumentType(string nameEng, string nameAlt, Status? status = null) : base(nameEng, nameAlt, status)
    {
    }
    private DocumentType() : base() { }
}
