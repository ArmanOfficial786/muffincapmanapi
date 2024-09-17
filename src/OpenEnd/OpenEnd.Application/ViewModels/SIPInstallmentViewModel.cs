namespace OpenEnd.Application.ViewModels;

public class SIPInstallmentViewModel
{
    public Guid Id { get; set; }
    public int SeqNo { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ActionDate { get; set; }
    public TransactionStatus Status { get; set; }
    public PaymentMode? PaymentMode { get; set; }
    public DateOnly? PaymentDate { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
    public Guid? TxnId { get; set; }
    public string? VendorTxnId { get; set; }

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<SIPInstallment, SIPInstallmentViewModel>()
                .ForMember(x => x.ActionDate, options => options.MapFrom(MapActionDate))
                .ForMember(x => x.Status, options => options.MapFrom(MapStatus));
        }

        private TransactionStatus? MapStatus(SIPInstallment installment, SIPInstallmentViewModel vm)
        {
            if (installment.TransactionDetail == null)
            {
                return TransactionStatus.Pending;
            }
            return installment.TransactionDetail.Transaction.TransactionStatus;
        }

        private DateTime? MapActionDate(SIPInstallment installment, SIPInstallmentViewModel vm)
        {
            if (installment.TransactionDetail == null)
            {
                return null;
            }
            return installment.TransactionDetail.Transaction.TransactionDate;
        }
    }
}
