namespace Shared.Domain.Entities.CommonEntities;
public class BaseContact
{
    public Guid Id { get; set; }
    public int SeqNo { get; private set; }
    public ContactType ContactType { get; private set; }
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
}
