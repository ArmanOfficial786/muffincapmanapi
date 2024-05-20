
using System.Net;
using System.Text.RegularExpressions;
using System;
using Security.Domain.Entities.BaseEntities;

namespace MutualFund.Domain.Entities.SchemeEntities;
public class SchemeCharge : AuditableEntity
{


    public SchemeChargeType ChargeType { get; private set; }

    public CalculationMode CalculationMode { get; private set; }
    public decimal Rate { get; private set; }
    public decimal RangeFrom { get; private set; }
    public decimal RangeTo { get; private set; }


    public SchemeCharge(SchemeChargeType ChargeType, CalculationMode CalculationMode, decimal rate, decimal rangeFrom, decimal rangeTo)
    {
        this.ChargeType= ChargeType;    
        this.CalculationMode = CalculationMode;
        Rate = rate;
        RangeFrom = rangeFrom;
        RangeTo = rangeTo;
       
    }
#pragma warning disable CS8618 

    //public void SchemeCharge();

     
    public void UpdateScheme
        (
    SchemeChargeType schemeChargeType,
    CalculationMode calculationMode,
    decimal rate,
    decimal rangeFrom,
    decimal rangeTo
   )
    {
        //schemeChargeType = SchemeChargeType;
        calculationMode = CalculationMode;
        rate = Rate;
        rangeFrom = RangeFrom;
        rangeTo = RangeTo;
    }

     

    private SchemeCharge() { }

}
