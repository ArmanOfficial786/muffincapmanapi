namespace MutualFund.Domain.Entities.TransactionEntities;
public class UnitTransaction : BaseEntity
{
    public Scheme Scheme { get; set; }
    public SchemeCustomer SchemeCustomer { get; set; }
    public TransactionSource TransactionSource { get; set; }
    public List<UnitTransactionDetail> UnitTransactionDetails { get; set; }
    public DateTime TransactionDate { get; set; }
    public UnitTransaction(Scheme scheme,
                           SchemeCustomer schemeCustomer,
                           TransactionSource transactionSource,
                           List<UnitTransactionDetail> unitTransactionDetails,
                           DateTime transactionDate)
    {
        Scheme = scheme;
        SchemeCustomer = schemeCustomer;
        TransactionSource = transactionSource;
        UnitTransactionDetails = unitTransactionDetails;
        TransactionDate = transactionDate;
    }

#pragma warning disable CS8618
    private UnitTransaction() { }
}
