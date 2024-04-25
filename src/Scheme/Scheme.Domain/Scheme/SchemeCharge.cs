namespace Scheme.Domain.Scheme;
public class SchemeCharge : BaseDatedEntity
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public Guid SchemeId { get; set; }
    public char P_F { get; set; }
    public decimal Rate { get; set; }
    public decimal RangeFrom { get; set; }
    public decimal RangeTo { get; set; }
    public SchemeCharge(int companyId, Guid schemeId, char p_F, decimal rate, decimal rangeFrom, decimal rangeTo)
    {
        CompanyId = companyId;
        SchemeId = schemeId;
        P_F = p_F;
        Rate = rate;
        RangeFrom = rangeFrom;
        RangeTo = rangeTo;
    }
#pragma warning disable CS8618 

    private SchemeCharge() { }
}
