
namespace Shared.Domain.Entities.InstitutionEntities;

public abstract class BaseInstitutionContact
{
    public Guid InstitutionId { get; set; }

    public int SeqNo { get; set; }

    public ContactType ContactType { get; set; }
    public string? ContactValue { get; set; }

    public int CountryId { get; set; }


    public BaseInstitutionContact(Guid institutionId, int seqNo, ContactType contactType, string? contactValue, int countryId)
    {
        InstitutionId = institutionId;
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        CountryId = countryId;
    }
}
