using Shared.Domain.Enums;

namespace Common.Application.ViewModel;
public record KYCContactViewModel
{
    public int SeqNo { get; init; }
    public ContactType ContactType { get; init; }
    public string? ContactValue { get; init; }
    public string? CountryCode { get; init; }

    public KYCContactViewModel(int seqNo, ContactType contactType, string? contactValue, string? countryCode)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryCode = countryCode;
    }
}
