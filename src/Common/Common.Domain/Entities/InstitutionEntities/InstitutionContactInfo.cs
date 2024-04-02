 using Common.Domain.Entities.AddressEntities;
using Common.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContactInfo
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }

    public int CountryId { get; set; }

    public virtual Country Country { get; set; } 

    public InstitutionContactInfo(Guid institutionId, int seqNo, ContactType contactType, string? contactValue, int countryId, Country country)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
        Country = country;
    }
}
