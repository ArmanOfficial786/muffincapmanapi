namespace Shared.Domain.Entities.LookupEntities;

#pragma warning disable S2094
public class RelationType : BaseLookup
{
    public RelationType(Company company, string nameEng, string nameAlt, Status? status = null) 
        : base(company, nameEng, nameAlt, status)
    {
    }

    private RelationType() : base() { }
}
