namespace OpenEnd.Application.ViewModels;

public class SIPAmendmentListViewModel
{
    public DateOnly Date { get; set; }
    public List<AmendFields> Fields { get; set; } = [];
    public AmendmentSIPInfoViewModel SipInfo { get; set; }
    public AmendmentType AmendmentType { get; set; }
    public VerificationStatus VerificationStatus { get; set; }

    public SIPAmendmentListViewModel(
        CustomerSIPAmendment newAmendment,
        CustomerSIPAmendment? oldAmendment
    )
    {
        Date = DateOnly.FromDateTime(newAmendment.EntryDate);
        AmendmentType = oldAmendment == null ? AmendmentType.Start : AmendmentType.Amend;
        SipInfo = new AmendmentSIPInfoViewModel(newAmendment);
        VerificationStatus = newAmendment.VerificationStatus;

        if (oldAmendment == null)
            return;

        if (newAmendment.StartDate != oldAmendment.StartDate)
            Fields.Add(
                new(
                    nameof(newAmendment.StartDate),
                    oldAmendment.StartDate.ToString(),
                    newAmendment.StartDate.ToString()
                )
            );

        if (newAmendment.EndDate != oldAmendment.EndDate)
            Fields.Add(
                new(
                    nameof(newAmendment.EndDate),
                    oldAmendment.EndDate?.ToString() ?? "-",
                    newAmendment.EndDate?.ToString() ?? "-"
                )
            );

        if (newAmendment.Amount != oldAmendment.Amount)
            Fields.Add(
                new(
                    nameof(newAmendment.Amount),
                    oldAmendment.Amount.ToString(),
                    newAmendment.Amount.ToString()
                )
            );

        if (newAmendment.IntervalType != oldAmendment.IntervalType)
            Fields.Add(
                new(
                    nameof(newAmendment.IntervalType),
                    oldAmendment.IntervalType.ToString(),
                    newAmendment.IntervalType.ToString()
                )
            );

        if (newAmendment.PaymentType != oldAmendment.PaymentType)
            Fields.Add(
                new(
                    nameof(newAmendment.PaymentType),
                    oldAmendment.PaymentType?.ToString() ?? "-",
                    newAmendment.PaymentType?.ToString() ?? "-"
                )
            );
    }
}

public class AmendmentSIPInfoViewModel
{
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public SIPIntervalType IntervalType { get; set; }
    public decimal Amount { get; set; }
    public SIPPaymentType? PaymentType { get; set; }
    public VerificationStatus VerificationStatus { get; set; }

    public AmendmentSIPInfoViewModel(CustomerSIPAmendment amendment)
    {
        StartDate = amendment.StartDate;
        EndDate = amendment.EndDate;
        IntervalType = amendment.IntervalType;
        Amount = amendment.Amount;
        PaymentType = amendment.PaymentType;
        VerificationStatus = amendment.VerificationStatus;
    }
}

public class AmendFields
{
    public string Name { get; set; }
    public string OldVal { get; set; }
    public string NewVal { get; set; }

    public AmendFields(string name, string oldVal, string newVal)
    {
        Name = name;
        OldVal = oldVal;
        NewVal = newVal;
    }
}

public enum AmendmentType
{
    Start,
    Cancel,
    Amend,
}
