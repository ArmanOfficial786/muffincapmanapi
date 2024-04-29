

namespace OpenEnd.Domain.Entities.TransactionEntities;
public class UnitTransaction : BaseEntity
{

    public SchemeCustomer SchemeCustomer { get; set; }
    public TransactionSource TransactionSource { get; set; }
    public List<UnitTransactionDetail> UnitTransactionDetails { get; set; }
    public DateTime TransactionDate { get; set; }
    public UnitTransaction(
                           SchemeCustomer schemeCustomer,
                           TransactionSource transactionSource,
                           List<UnitTransactionDetail> unitTransactionDetails,
                           DateTime transactionDate)
    {

        SchemeCustomer = schemeCustomer;
        TransactionSource = transactionSource;
        UnitTransactionDetails = unitTransactionDetails;
        TransactionDate = transactionDate;
    }

#pragma warning disable CS8618
    private UnitTransaction() { }
}
