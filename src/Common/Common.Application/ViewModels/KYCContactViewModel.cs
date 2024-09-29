namespace Common.Application.ViewModels;

public record KYCContactViewModel
{
    public Guid? Id { get; set; }
    public int SeqNo { get; init; }
    public ContactType ContactType { get; init; }
    public string? ContactValue { get; init; }
    public string? CountryCode { get; init; }

    public KYCContactViewModel(
        Guid? id,
        int seqNo,
        ContactType contactType,
        string? contactValue,
        string? countryCode
    )
    {
        Id = id;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }
}
