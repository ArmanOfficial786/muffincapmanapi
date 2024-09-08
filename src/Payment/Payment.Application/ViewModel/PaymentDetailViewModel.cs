using System.Text.Json;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Application.ViewModel;
public class PaymentDetailViewModel
{
    public Guid TxnId { get; set; }
    public bool IsSuccess { get; set; }
    public string? VendorTXNID { get; set; }
    // TODO: Check for reference in Payment API
    public string? Reference { get; set; }
    public string? TranStatus { get; set; }
    public string? TranDescription { get; set; }
    public decimal Amount { get; set; }
    public DateTime? TranDate { get; set; }
    public string? ReturnUrl { get; set; }
    public string? Remarks1 { get; set; }
    public string? Remarks2 { get; set; }
    public string? Remarks3 { get; set; }
    public string? GatewayId { get; set; }
    public PaymentGateway? Gateway => string.IsNullOrEmpty(GatewayId) ? null : (PaymentGateway)int.Parse(GatewayId);

    /// <summary>
    /// Construct from decrypted json payload
    /// </summary>
    /// <param name="json">Decrypted json payload</param>
    /// <exception cref="InvalidOperationException"></exception>
    public PaymentDetailViewModel(string json)
    {
        var paymentDetail = JsonSerializer.Deserialize<PaymentResponseDetail>(json)
            ?? throw new InvalidOperationException("Failed to deserialize PaymentDetail.");
        TxnId = string.IsNullOrEmpty(paymentDetail.TXNID) ? throw new Exception("TxnId cannot be null") : Guid.Parse(paymentDetail.TXNID);
        IsSuccess = paymentDetail.IsSuccess;
        VendorTXNID = paymentDetail.VendorTXNID;
        TranStatus = paymentDetail.TranStatus;
        TranDescription = paymentDetail.TranDescription;
        Amount = paymentDetail.Amount;
        TranDate = paymentDetail.TranDate;
        ReturnUrl = paymentDetail.ReturnUrl;
        Remarks1 = paymentDetail.Remarks1;
        Remarks2 = paymentDetail.Remarks2;
        Remarks3 = paymentDetail.Remarks3;
        GatewayId = paymentDetail.gateway_id;
    }
}
