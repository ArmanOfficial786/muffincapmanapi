namespace Shared.Domain.Entities.LookupEntities;

#pragma warning disable S2094
public class RelationType : BaseLookup
{
    public RelativeTypeEnum RelativeTypeCode { get; set; }
    public RelationType(Company company, string nameEng, string nameAlt, Status? status = null, RelativeTypeEnum relativeTypeCode = default)
        : base(company, nameEng, nameAlt, status)
    {
        RelativeTypeCode = relativeTypeCode;
    }

    private RelationType() : base() { }
}
