



namespace MutualFund.Domain.Entities.TranasactionEntities;
public class UnitTransaction:BaseEntity
{
    public Scheme Scheme { get; set; }
    public SchemeCustomer SchemeCustomer { get; set; }
    public string TransactionId { get; set; }
    public TransactionSource TransactionSource { get; set; }
    public decimal Unit { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public UnitTransaction(Scheme scheme,
        SchemeCustomer schemeCustomer,  
                           string transactionId,
                           TransactionSource transactionSource,
                           decimal unit,
                           decimal amount,
                           DateTime transactionDate)
    {
        Scheme = scheme;
        SchemeCustomer = schemeCustomer;
        TransactionId = transactionId;
        TransactionSource = transactionSource;
        Unit = unit;
        Amount = amount;
        TransactionDate = transactionDate;
    }
}
