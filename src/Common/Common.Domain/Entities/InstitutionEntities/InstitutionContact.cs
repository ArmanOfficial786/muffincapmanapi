
namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContact : BaseInstitutionContact
{


    public virtual Country Country { get; set; }

    public InstitutionContact(Guid institutionId, int seqNo, ContactType contactType, string? contactValue, int countryId, Country country)
    : base(institutionId, seqNo, contactType, contactValue, countryId)
    {

        Country = country;
    }
}
