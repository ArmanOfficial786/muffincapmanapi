namespace Shared.Domain.Entities.LookupEntities;

#pragma warning disable S2094
public class RelationType : BaseLookup
{
    public RelativeTypeEnum RelativeTypeCode { get; set; }
    public Gender Gender { get; set; }

    public RelationType(
        Company company,
        string nameEng,
        string nameAlt,
        Status? status = null,
        RelativeTypeEnum relativeTypeCode = default,
        Gender gender = default
    )
        : base(company, nameEng, nameAlt, status)
    {
        RelativeTypeCode = relativeTypeCode;
        Gender = gender;
    }

    private RelationType()
        : base() { }
}
