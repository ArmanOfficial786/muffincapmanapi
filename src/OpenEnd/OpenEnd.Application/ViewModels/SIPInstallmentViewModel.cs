namespace OpenEnd.Application.ViewModels;

public class SIPInstallmentViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    public decimal Amount { get; set; }
    public DateTime ActionDate { get; set; }
    public TransactionStatus Status { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public DateOnly PaymentDate { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
    public Guid TxnId { get; set; }
    public string? VendorTxnId { get; set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<SIPInstallment, SIPInstallmentViewModel>()
                .ForMember(
                    x => x.ActionDate,
                    options => options.MapFrom(i => i.TransactionDetail.Transaction.TransactionDate)
                )
                .ForMember(
                    x => x.Status,
                    options =>
                        options.MapFrom(i => i.TransactionDetail.Transaction.TransactionStatus)
                );
        }
    }
}
