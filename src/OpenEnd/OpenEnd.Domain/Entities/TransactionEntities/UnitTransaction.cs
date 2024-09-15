namespace OpenEnd.Domain.Entities.TransactionEntities;

public class UnitTransaction : BaseEntity
{
    public SchemeCustomer SchemeCustomer { get; private set; }
    public TransactionSource TransactionSource { get; private set; }
    private readonly List<UnitTransactionDetail> _details = [];
    public IReadOnlyCollection<UnitTransactionDetail> Details => _details.AsReadOnly();
    private readonly List<UnitTransactionPayment> _payments = [];
    public IReadOnlyCollection<UnitTransactionPayment> Payments => _payments.AsReadOnly();
    public TransactionStatus? TransactionStatus =>
        Payments?.OrderByDescending(p => p.TransactionDate).LastOrDefault()?.TransactionStatus;
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    public UnitTransaction(SchemeCustomer schemeCustomer, TransactionSource transactionSource)
    {
        SchemeCustomer = schemeCustomer;
        TransactionSource = transactionSource;
    }

#pragma warning disable CS8618
    private UnitTransaction() { }

    public UnitTransactionDetail AddDetail(
        TransactionType transactionType,
        decimal? unit,
        decimal? amount
    )
    {
        var tranDetail = new UnitTransactionDetail(this, transactionType, unit, amount);
        _details.Add(tranDetail);
        return tranDetail;
    }

    public UnitTransactionPayment AddGatewayPayment(PaymentResponseEvent paymentResponse)
    {
        if (paymentResponse.VendorTxnId == null)
            throw new NoVendorTxnIdException();
        var tranPayment = new UnitTransactionPayment(
            paymentResponse.VendorTxnId,
            paymentResponse.Amount,
            paymentResponse.Reference,
            PaymentMode.Gateway,
            paymentResponse.PaymentGateway
        );
        _payments.Add(tranPayment);
        return tranPayment;
    }

    public UnitTransactionPayment AddPayment(
        string vendorTxnId,
        decimal amount,
        string tranRef,
        PaymentMode paymentMode,
        PaymentGateway gateway
    )
    {
        var tranPayment = new UnitTransactionPayment(
            vendorTxnId,
            amount,
            tranRef,
            paymentMode,
            gateway
        );
        _payments.Add(tranPayment);
        return tranPayment;
    }
}
