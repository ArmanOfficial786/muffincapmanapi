namespace OpenEnd.Domain.Entities.TransactionEntities;
public class UnitTransaction : BaseEntity
{
    public SchemeCustomer SchemeCustomer { get; private set; }
    public TransactionSource TransactionSource { get; private set; }
    private readonly List<UnitTransactionDetail> _details = [];
    public IReadOnlyCollection<UnitTransactionDetail> Details => _details.AsReadOnly();
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public UnitTransaction(
        SchemeCustomer schemeCustomer,
        TransactionSource transactionSource
    )
    {
        SchemeCustomer = schemeCustomer;
        TransactionSource = transactionSource;
    }

#pragma warning disable CS8618
    private UnitTransaction() { }

    public UnitTransactionDetail AddDetail(TransactionType transactionType, decimal? unit, decimal? amount)
    {
        var tranDetail = new UnitTransactionDetail(transactionType, unit, amount);
        _details.Add(tranDetail);
        return tranDetail;
    }
}
