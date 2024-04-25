
namespace MutualFund.Domain.Entities.SchemeEntities;
public class SchemeCharge : BaseDatedEntity
{

    public Company Company { get; private set; }

    public Scheme Scheme { get; private set; }
    public SchemeChargeType ChargeType { get; private set; }

    public CalculationMode CalculationMode { get; private set; }
    public decimal Rate { get; private set; }
    public decimal RangeFrom { get; private set; }
    public decimal RangeTo { get; private set; }
    public SchemeCharge(Company company, Scheme scheme, CalculationMode CalculationMode, decimal rate, decimal rangeFrom, decimal rangeTo)
    {
        Company = company;
        Scheme = scheme;
        this.CalculationMode = CalculationMode;
        Rate = rate;
        RangeFrom = rangeFrom;
        RangeTo = rangeTo;
    }
#pragma warning disable CS8618 

    private SchemeCharge() { }
}
