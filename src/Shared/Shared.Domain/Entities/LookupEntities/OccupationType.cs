using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public class OccupationType : BaseLookup
{
    public OccupationType(string nameEng, string nameAlt, Status? status = null) : base(nameEng, nameAlt, status)
    {
    }

    private OccupationType() : base() { }
}
