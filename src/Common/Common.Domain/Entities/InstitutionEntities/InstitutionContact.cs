
using Shared.Domain.Entities.CommonEntities;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContact : BaseContact
{
    public InstitutionContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    : base(seqNo, contactType, contactValue, country)
    {
    }
    private InstitutionContact() { }
}
