using System.Text.Json.Serialization;
using Security.Domain.Entities.BaseEntities;

namespace MutualFund.Domain.Entities.SchemeEntities;
public class SchemeCharge : AuditableEntity
{

    [JsonConverter(typeof(SchemeChargeType))]
    public SchemeChargeType ChargeType { get; private set; }

    [JsonConverter(typeof(CalculationMode))]
    public CalculationMode CalculationMode { get; private set; }
    public decimal Rate { get; private set; }
    public decimal RangeFrom { get; private set; }
    public decimal RangeTo { get; private set; }


    public SchemeCharge(SchemeChargeType ChargeType, CalculationMode calculationMode, decimal rate, decimal rangeFrom, decimal rangeTo)
    {
        this.ChargeType = ChargeType;
        this.CalculationMode = calculationMode;
        Rate = rate;
        RangeFrom = rangeFrom;
        RangeTo = rangeTo;

    }
#pragma warning disable CS8618

    //public void SchemeCharge();


    public void UpdateSchemeCharge
        (
    SchemeChargeType chargeType,
    CalculationMode calculationMode,
    decimal rate,
    decimal rangeFrom,
    decimal rangeTo
   )
    {
        chargeType = ChargeType;
        calculationMode = CalculationMode;
        rate = Rate;
        rangeFrom = RangeFrom;
        rangeTo = RangeTo;
    }



    private SchemeCharge() { }

}
