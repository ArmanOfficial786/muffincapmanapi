namespace OpenEnd.Application.ViewModels;

public class SIPInstallmentViewModel
{
    public Guid Id { get; set; }
    public string InstallmentName { get; set; }
    public int SeqNo { get; set; }
    public decimal Amount { get; set; }
    public DateTime? ActionDate { get; set; }
    public TransactionStatus Status { get; set; }
    public PaymentMode? PaymentMode { get; set; }
    public DateOnly? PaymentDate { get; set; }
    public VerificationStatus VerificationStatus { get; set; }
    public Guid? TxnId { get; set; }
    public string? VendorTxnId { get; set; }
    public string? Payload { get; set; }
    public SIPInstallmentViewModel(string installmentName)
    {
        InstallmentName = installmentName;
    }

#pragma warning disable CS8618
    public SIPInstallmentViewModel() { }
#pragma warning restore CS8618

    public class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<SIPInstallment, SIPInstallmentViewModel>()
                .ForMember(x => x.ActionDate, options => options.MapFrom(MapActionDate))
                .ForMember(x => x.Status, options => options.MapFrom(MapStatus))
                .ForMember(x => x.InstallmentName, options => options.MapFrom(MapInstallmentName));

            _ = CreateMap<UnitTransaction, SIPInstallmentViewModel>();
        }

        private string MapInstallmentName(SIPInstallment installment, SIPInstallmentViewModel vm)
        {
            return installment.SIPAmendment.IntervalType switch
            {
                SIPIntervalType.Quarterly => installment.InstallmentDate.ToString("yyyy MMM"),
                SIPIntervalType.Monthly => installment.InstallmentDate.ToString("yyyy MMM"),
                SIPIntervalType.HalfYearly => installment.InstallmentDate.ToString("yyyy MMM"),
                SIPIntervalType.Yearly => installment.InstallmentDate.ToString("yyyy"),
                _ => throw new InvalidInstallmentException(),
            };
        }

        private TransactionStatus? MapStatus(SIPInstallment installment, SIPInstallmentViewModel vm)
        {
            if (installment.TransactionDetail == null)
            {
                return null;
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



