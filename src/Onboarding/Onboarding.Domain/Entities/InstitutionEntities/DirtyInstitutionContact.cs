namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContact : BaseInstitutionContact
{


    public virtual Country Country { get; set; }

    public DirtyInstitutionContact(Guid institutionId, int seqNo, ContactType contactType, string? contactValue, int countryId, Country country)
    : base(institutionId, seqNo, contactType, contactValue, countryId)
    {

        Country = country;
    }
}
