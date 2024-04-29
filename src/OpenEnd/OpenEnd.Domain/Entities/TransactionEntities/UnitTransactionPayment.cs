using Security.Domain.Entities.BaseEntities;

namespace OpenEnd.Domain.Entities.TransactionEntities;
public class UnitTransactionPayment : BaseEntity
{
    public UnitTransaction UnitTransaction { get; set; }
    public string TXNID { get; set; }
    public string VendorTXNID { get; set; }

    public decimal Amount { get; set; }
    public string TransactionReference { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime ReconciliationDate { get; set; }
    public TransactionGateway TransactionGateway { get; set; }

    public TransactionStatus TransactionStatus { get; set; }
    public UnitTransactionPayment(UnitTransaction unitTransaction,
                                  string tXNID,
                                  string vendorTXNID,
                                  decimal amount,
                                  string transactionReference,
                                  DateTime transactionDate,
                                  DateTime reconciliationDate,
                                  TransactionGateway transactionGateway,
                                  TransactionStatus transactionStatus)
    {
        UnitTransaction = unitTransaction;
        TXNID = tXNID;
        VendorTXNID = vendorTXNID;
        Amount = amount;
        TransactionReference = transactionReference;
        TransactionDate = transactionDate;
        ReconciliationDate = reconciliationDate;
        TransactionGateway = transactionGateway;
        TransactionStatus = transactionStatus;
    }


#pragma warning disable CS8618
    private UnitTransactionPayment() { }
}
