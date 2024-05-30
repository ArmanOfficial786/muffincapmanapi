using Shared.Domain.Enums;

namespace Shared.Domain.Entities.LookupEntities;

public class OccupationType : BaseLookup
{
    public OccupationType(Company company, string nameEng, string nameAlt, Status? status = null) 
        : base(company, nameEng, nameAlt, status)
    {
    }

    private OccupationType() : base() { }
}
