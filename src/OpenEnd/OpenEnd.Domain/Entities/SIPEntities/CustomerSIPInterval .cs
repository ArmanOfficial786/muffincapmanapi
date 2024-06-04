using OpenEnd.Domain.Entities.TransactionEntities;

namespace OpenEnd.Domain.Entities.SIPEntities;
public class CustomerSIPInterval : BaseDatedEntity
{
    public CustomerSIP CustomerSIP { get; private set; }
    public int Year { get; private set; }
    public int SeqNo { get; private set; }
    public decimal Amount { get; private set; }
    public decimal ReceivedAmount { get; private set; }
    public DateOnly IntervalDate { get; private set; }
    public UnitTransactionDetail TransactionDetail { get; private set; }
    public CustomerSIPInterval(CustomerSIP customerSIP, decimal amount, decimal receivedAmount, DateOnly intervalDate, UnitTransactionDetail transactionDetail)
    {
        CustomerSIP = customerSIP;
        Amount = amount;
        ReceivedAmount = receivedAmount;
        IntervalDate = intervalDate;
        TransactionDetail = transactionDetail;

    }


#pragma warning disable CS8618
    private CustomerSIPInterval() { }
}
