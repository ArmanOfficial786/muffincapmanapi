using System.ComponentModel.DataAnnotations;

namespace OpenEnd.Domain.Entities.TransactionEntities;
public class UnitTransactionPayment : BaseEntity
{
    public UnitTransaction UnitTransaction { get; private set; }
    [MaxLength(100)]
    public string TXNID { get; private set; }
    [MaxLength(100)]
    public string VendorTXNID { get; private set; }

    public decimal Amount { get; private set; }
    [MaxLength(100)]
    public string TransactionReference { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public DateTime ReconciliationDate { get; private set; }
    public TransactionGateway TransactionGateway { get; private set; }

    public TransactionStatus TransactionStatus { get; private set; }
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
