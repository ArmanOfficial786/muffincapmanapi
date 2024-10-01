namespace OpenEnd.Domain.Entities.SIPEntities;

public class SIPInstallment : BaseDatedEntity
{
    public CustomerSIP SIP { get; private set; }
    public int Year { get; private set; }
    public int SeqNo { get; private set; }
    public decimal Amount { get; private set; }
    public DateOnly InstallmentDate { get; private set; }
    public InstallmentStatus installmentStatus { get; private set; } = InstallmentStatus.Unpaid;
    public UnitTransactionDetail? TransactionDetail { get; private set; }
    public CustomerSIPAmendment SIPAmendment { get; private set; }

    public SIPInstallment(
        CustomerSIP sip,
        CustomerSIPAmendment sipAmendment,
        decimal amount,
        SIPIntervalType intervalType,
        DateOnly intervalDate,
        UnitTransactionDetail? transactionDetail
    )
    {
        SIP = sip;
        SIPAmendment = sipAmendment;
        Amount = amount;
        InstallmentDate = intervalDate;
        TransactionDetail = transactionDetail;
        Year = InstallmentDate.Year;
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
    public SIPInstallment() { }

    public void SetTransactionDetail(UnitTransactionDetail transactionDetail)
    {
        TransactionDetail = transactionDetail;
    }
    public void SetVerified()
    {
        this.installmentStatus = InstallmentStatus.Paid;
    }
}
