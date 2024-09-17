using System.ComponentModel.DataAnnotations;
using Payment.Domain.Enums;

namespace OpenEnd.Domain.Entities.TransactionEntities;

public class UnitTransactionPayment : BaseEntity
{
    [MaxLength(100)]
    public string VendorTxnId { get; private set; }

    public decimal Amount { get; private set; }

    [MaxLength(100)]
    public string? TransactionReference { get; private set; }
    public DateTime TransactionDate { get; private set; } = DateTime.UtcNow;
    public DateTime? ReconciliationDate { get; private set; }
    public PaymentMode PaymentMode { get; private set; }
    public PaymentGateway? PaymentGateway { get; private set; }
    public TransactionStatus TransactionStatus { get; private set; } = TransactionStatus.Pending;

    public UnitTransactionPayment(
        string vendorTxnId,
        decimal amount,
        string? transactionReference,
        PaymentMode paymentMode,
        PaymentGateway? paymentGateway,
        bool? IsSuccess = null
    )
    {
        VendorTxnId = vendorTxnId;
        Amount = amount;
        TransactionReference = transactionReference;
        PaymentMode = paymentMode;
        PaymentGateway = paymentGateway;
        if (IsSuccess.HasValue && IsSuccess.Value)
            TransactionStatus = TransactionStatus.Success;
        else
            TransactionStatus = TransactionStatus.Pending;
    }

    public void Update(bool IsSuccess)
    {
        if (IsSuccess)
            TransactionStatus = TransactionStatus.Success;
        else
            TransactionStatus = TransactionStatus.Pending;
    }

#pragma warning disable CS8618
    private UnitTransactionPayment() { }
}
