namespace Common.Domain.Entities.InstitutionEntities;

public class Institution : BaseInstitution
{
    private readonly List<InstitutionAddress> _institutionAddresses = new();

    [NotMapped]
    public IReadOnlyCollection<InstitutionAddress> InstitutionAddresses => _institutionAddresses.AsReadOnly();

    private readonly List<InstitutionContact> _institutionContacts = new();

    [NotMapped]
    public IReadOnlyCollection<InstitutionContact> InstitutionContacts => _institutionContacts.AsReadOnly();

    private readonly List<InstitutionContactPerson> _institutionContactPersons = new();

    [NotMapped]
    public IReadOnlyCollection<InstitutionContactPerson> InstitutionContactPersons => _institutionContactPersons.AsReadOnly();

    private readonly List<InstitutionDocument> _institutionDocuments = new();

    [NotMapped]
    public IReadOnlyCollection<InstitutionDocument> InstitutionDocuments => _institutionDocuments.AsReadOnly();

    public Institution(string name, string boid, string? telno, string? pan)
        : base(name, boid, telno, pan)
    {
    }
    private Institution() { }

    public void AddAddress(InstitutionAddress address)
    {
        _institutionAddresses.Add(address);
    }

    public void AddContact(InstitutionContact contact)
    {
        _institutionContacts.Add(contact);
    }

    public void AddInstitutionContactPerson(InstitutionContactPerson contactPerson)
    {
        _institutionContactPersons.Add(contactPerson);
    }

    public void AddDocument(InstitutionDocument document)
    {

        _institutionDocuments.Add(document);
    }
}
