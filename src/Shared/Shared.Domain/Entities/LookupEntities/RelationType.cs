using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

#pragma warning disable S2094
public class RelationType : BaseLookup 
{
    public RelationType(string nameEng, string nameAlt, Status? status = null) : base(nameEng, nameAlt, status)
    {
    }

    private RelationType() : base() { }
}
