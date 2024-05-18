using Security.Domain.Entities.BaseEntities;
using Shared.Domain.Enums;

namespace Shared.Domain.Entities.CommonEntities;
public class BaseContact : BaseDatedEntity
{
    public int SeqNo { get; private set; }
    public ContactType ContactType { get; private set; }
    [MaxLength(50)]
    public string? ContactValue { get; private set; }
    public Country Country { get; private set; }
    public BaseContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        Country = country;
    }
#pragma warning disable CS8618
    protected BaseContact() { }

    public void UpdateContact(int seqNo, ContactType contactType, string? contactValue, Country country)
    {
        SeqNo = seqNo;
        ContactType = contactType;
        ContactValue = contactValue;
        Country = country;
    }
}
