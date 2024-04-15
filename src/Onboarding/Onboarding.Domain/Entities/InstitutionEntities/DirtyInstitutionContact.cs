using Shared.Domain.Entities.CommonEntities;

namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitutionContact : BaseContact
{
    public DirtyInstitutionContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    : base(seqNo, contactType, contactValue, country)
    {
    }
    private DirtyInstitutionContact() { }
}
