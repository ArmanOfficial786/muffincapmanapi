

namespace OpenEnd.Domain.Entities.TransactionEntities;
public class UnitTransactionDetail : BaseEntity
{
    public UnitTransaction UnitTransaction { get; private set; }
    public TransactionType TransactionType { get; private set; }
    public decimal Unit { get; private set; }
    public decimal Amount { get; private set; }
    public UnitTransactionDetail(UnitTransaction unitTransaction, TransactionType transactionType, decimal unit, decimal amount)
    {
        UnitTransaction = unitTransaction;
        TransactionType = transactionType;
        Unit = unit;
        Amount = amount;
    }

#pragma warning disable CS8618 
    private UnitTransactionDetail() { }

}
