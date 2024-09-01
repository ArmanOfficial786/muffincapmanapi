using OpenEnd.Domain.Entities.TransactionEntities;

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPInterval : BaseDatedEntity
{
    public int Year { get; private set; }
    public int SeqNo { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly IntervalDate { get; private set; }
    public UnitTransactionDetail TransactionDetail { get; private set; }
    public CustomerSIPInterval(decimal amount, SIPIntervalType intervalType, DateOnly intervalDate, UnitTransactionDetail transactionDetail)
    {
        Amount = amount;
        IntervalDate = intervalDate;
        TransactionDetail = transactionDetail;
        Year = IntervalDate.Year;
        SeqNo = intervalType switch
        {
            SIPIntervalType.Monthly => intervalDate.Month,
            SIPIntervalType.Quarterly => intervalDate.Month switch
            {
                1 or 2 or 3 => 1,
                4 or 5 or 6 => 2,
                7 or 8 or 9 => 3,
                10 or 11 or 12 => 4,
                _ => throw new Exception("Invalid Month"),
            },
            SIPIntervalType.Yearly => 1,
            _ => throw new Exception("Invalid Interval Type"),
        };
    }
#pragma warning disable CS8618
    private CustomerSIPInterval() { }
}
