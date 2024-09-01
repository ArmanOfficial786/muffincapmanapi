using System.ComponentModel.DataAnnotations;
using Payment.Domain.Enums;

namespace OpenEnd.Domain.Entities.TransactionEntities;
public class UnitTransactionPayment : BaseEntity
{
    public UnitTransaction UnitTransaction { get; private set; }
    [MaxLength(100)]
    public string TxnId { get; private set; }
    [MaxLength(100)]
    public string VendorTxnId { get; private set; }

    public decimal Amount { get; private set; }
    [MaxLength(100)]
    public string TransactionReference { get; private set; }
    public DateTime TransactionDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ReconciliationDate { get; private set; }
    public PaymentMode PaymentMode { get; private set; }
    public PaymentGateway? PaymentGateway { get; private set; }
    public TransactionStatus TransactionStatus { get; private set; } = TransactionStatus.Pending;
    public UnitTransactionPayment(
        UnitTransaction unitTransaction,
        string txnId,
        string vendorTxnId,
        decimal amount,
        string transactionReference,
        PaymentMode paymentMode,
        PaymentGateway paymentGateway
    )
    {
        UnitTransaction = unitTransaction;
        TxnId = txnId;
        VendorTxnId = vendorTxnId;
        Amount = amount;
        TransactionReference = transactionReference;
        PaymentMode = paymentMode;
        PaymentGateway = paymentGateway;
    }


#pragma warning disable CS8618
    private UnitTransactionPayment() { }
}
