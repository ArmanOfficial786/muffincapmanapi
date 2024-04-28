namespace MutualFund.Domain.Entities.TransactionEntities;
public class UnitTransactionDetail : BaseEntity
{
    public UnitTransaction UnitTransaction { get; set; }
    public TransactionType TransactionType { get; set; }
    public decimal Unit { get; set; }
    public decimal Amount { get; set; }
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
