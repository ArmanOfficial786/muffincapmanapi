namespace OpenEnd.Domain.Enums.SIP;
public enum SIPParameter
{
    [Description("Monthly,Quarterly,Yearly")]
    IntervalType,
    StartDate,
    EndDate,
    Amount,
    [Description("R2P,Emandate,StandingInstruction")]
    SIPPaymentType

}
