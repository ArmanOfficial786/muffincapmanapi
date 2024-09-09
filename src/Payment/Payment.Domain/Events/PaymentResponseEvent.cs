namespace Payment.Domain.Events;
public class PaymentResponseEvent : BaseEvent
{
    public Guid TxnId { get; set; }
    public string? VendorTxnId { get; set; }
    public string? Reference { get; set; }
    public decimal Amount { get; set; }
    public PaymentGateway? PaymentGateway { get; set; }
    public bool IsSuccess { get; set; }

    public PaymentResponseEvent(
        Guid txnId,
        string? vendorTxnId,
        string? reference,
        decimal amount,
        PaymentGateway? paymentGateway,
        bool isSuccess
    )
    {
        TxnId = txnId;
        VendorTxnId = vendorTxnId;
        Reference = reference;
        Amount = amount;
        PaymentGateway = paymentGateway;
        IsSuccess = isSuccess;
    }
}
