namespace MutualFund.Domain.Enums.Transaction;
public enum TransactionGateway
{
    [Description("Cash Paid")]
    Cash,
    [Description("Cheque")]
    Cheque,
    [Description("Nepal Payment Solution")]
    NPS,
    [Description("Esewa Wallet")]
    Esewa,
    [Description("Khalti Wallet")]
    Khalti,
    [Description("ConnectIPS Wallet")]
    ConnectIps,

}
