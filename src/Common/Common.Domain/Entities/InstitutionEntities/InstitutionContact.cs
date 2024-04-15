
namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionContact : BaseInstitutionContact
{
    public InstitutionContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    : base(seqNo, contactType, contactValue, country)
    {
    }
}
