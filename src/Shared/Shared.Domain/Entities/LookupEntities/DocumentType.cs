using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public class DocumentType(string nameEng, string nameAlt, Status? status = null) : BaseLookup(nameEng, nameAlt, status)
{
}
