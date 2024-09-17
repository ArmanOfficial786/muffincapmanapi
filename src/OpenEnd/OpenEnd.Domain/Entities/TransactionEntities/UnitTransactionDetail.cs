namespace OpenEnd.Domain.Entities.TransactionEntities;

public class UnitTransactionDetail : BaseEntity
{
    public UnitTransaction Transaction { get; private set; }
    public TransactionType TransactionType { get; private set; }
    public decimal? Unit { get; private set; }
    public decimal? Amount { get; private set; }
    public SchemeCustomerUnit? CustomerUnit { get; private set; }

    public UnitTransactionDetail(
        UnitTransaction transaction,
        TransactionType transactionType,
        decimal? unit,
        decimal? amount
    )
    {
        Transaction = transaction;
        if (unit == null && amount == null)
        {
            throw new Exception("Provide either unit or amount");
        }
        else if (unit != null && amount != null)
        {
            throw new Exception("Cannot provide both unit and amount");
        }
        TransactionType = transactionType;
        Unit = unit;
        Amount = amount;
    }

#pragma warning disable CS8618
    private UnitTransactionDetail() { }

    public void SetUnit(SchemeCustomerUnit unit)
    {
        CustomerUnit = unit;
    }
}
