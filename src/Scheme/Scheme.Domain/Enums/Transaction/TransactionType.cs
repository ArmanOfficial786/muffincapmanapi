namespace MutualFund.Domain.Enums.Transaction;
public enum TransactionType
{
    [Description("Systematic Investment Plan")]
    SIP,
    [Description("Unit Purchase")]
    UP,
    [Description("Dividend Reinvestment Plan")]
    DERP,
    [Description("Systematic Withdrawal Plan")]
    SWP
}
