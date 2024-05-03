

namespace MutualFund.Domain.Enums;
public enum SchemeChargeType
{
    [Description("Entry Load")]
    EntryLoad,
    [Description("DP Charge")]
    DPCharge,
    [Description("Exit Load")]
    ExitLoad,
    [Description("SEBON Fee")]
    SebonCharge,
    [Description("Capital Gain Tax")]
    CapitalGainTax,
}
