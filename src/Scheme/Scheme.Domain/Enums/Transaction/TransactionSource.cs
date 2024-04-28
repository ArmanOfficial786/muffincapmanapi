namespace MutualFund.Domain.Enums.Transaction;
public enum TransactionSource
{
    [Description("Office Portal")]
    Office,
    [Description("Online Portal")]
    Client,
    [Description("Mobile App from PCS")]
    MobileApp,
    [Description("Third Party App")]
    WebApi
}
