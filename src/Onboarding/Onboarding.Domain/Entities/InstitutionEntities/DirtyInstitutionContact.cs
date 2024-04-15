namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContact : BaseInstitutionContact
{
    public DirtyInstitutionContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    : base(seqNo, contactType, contactValue, country)
    {
    }
}
