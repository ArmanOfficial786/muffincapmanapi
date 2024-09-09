namespace OpenEnd.Domain.Enums.Transaction;
public enum PaymentMode
{
    [Description("Cash")]
    Cash,
    [Description("Cheque")]
    Cheque,
    [Description("Payment Gateway")]
    Gateway,
    [Description("R2P")]
    R2P,
    [Description("E-Mandate")]
    Emandate,
    [Description("Standing Instruction")]
    StandingInstruction
}
