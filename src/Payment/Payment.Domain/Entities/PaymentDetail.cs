namespace Payment.Domain.Entities;

public class PaymentDetail
{
    public string? module_id { get; set; }
    public string? submodule_id { get; set; }
    public string? gateway_id { get; set; }
    public string? TXNID { get; set; }
    public string? VendorTXNID { get; set; }
    public string? TranStatus { get; set; }
    public string? TranDescription { get; set; }
    public decimal Amount { get; set; }
    public DateTime? TranDate { get; set; }
    public string? ReturnUrl { get; set; }
    public string? Remarks1 { get; set; }
    public string? Remarks2 { get; set; }
    public string? Remarks3 { get; set; }
}
