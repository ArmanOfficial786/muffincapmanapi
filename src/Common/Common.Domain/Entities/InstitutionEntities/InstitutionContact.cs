
using Shared.Domain.Entities.CommonEntities;
using Shared.Domain.Enums;

namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContact : BaseContact
{
    public InstitutionContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    : base(seqNo, contactType, contactValue, country)
    {
    }
}
