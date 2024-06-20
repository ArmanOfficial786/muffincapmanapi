namespace Onboarding.Domain.Entities.InstitutionEntities;

public class DirtyInstitution : BaseInstitution
{

    private readonly List<DirtyInstitutionAddress> _institutionAddresses = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyInstitutionAddress> InstitutionAddresses => _institutionAddresses.AsReadOnly();

    private readonly List<DirtyInstitutionContact> _institutionContacts = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyInstitutionContact> InstitutionContacts => _institutionContacts.AsReadOnly();

    private readonly List<DirtyInstitutionContactPerson> _institutionContactPersons = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyInstitutionContactPerson> InstitutionContactPersons => _institutionContactPersons.AsReadOnly();

    private readonly List<DirtyInstitutionDocument> _institutionDocuments = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyInstitutionDocument> InstitutionDocuments => _institutionDocuments.AsReadOnly();

    public DirtyInstitution(string name, string boid, string? telno, string? pan)
        : base(name, boid, telno, pan)
    {
    }

#pragma warning disable CS8618
    public DirtyInstitution() { }

    public void UpdateInstitution(string name, string boid, string? telNo, string? pan)
    {
        Name = name;
        Boid = boid;
        TelNo = telNo;
        Pan = pan;
    }

    public void AddAddress(DirtyInstitutionAddress address)
    {
        _institutionAddresses.Add(address);
    }
    public void AddContact(DirtyInstitutionContact contact)
    {
        _institutionContacts.Add(contact);
    }
    public void AddDocument(DirtyInstitutionDocument document)
    {
        _institutionDocuments.Add(document);
    }

    public void AddContactPersonInfo(int seqNo, DirtyPerson person, InstitutionDesignation designation)
    {
        var contactPersonInfo = new DirtyInstitutionContactPerson(seqNo, person, designation);
        _institutionContactPersons.Add(contactPersonInfo);
    }
    public void RemoveInstitutionContactPerson(DirtyInstitutionContactPerson person)
    {
        _institutionContactPersons.Remove(person);
    }

}
public static class InstitutionExtensions
{
    public static Institution ToCleanInstitution(this DirtyInstitution dirtyInstitution)
    {
        Institution institution = new(dirtyInstitution.Name,
            dirtyInstitution.Boid,
            dirtyInstitution.TelNo,
            dirtyInstitution.Pan
        );
        foreach (var address in dirtyInstitution.InstitutionAddresses)
        {
            var Addresses = new InstitutionAddress(address.AddressType,
                address.Country,
                address.Province,
                address.StateName,
                address.City,
                address.Municipality,
                address.WardNo,
                address.AddressLine1,
                address.AddressLine2
                );

            institution.AddAddress(Addresses);
        }
        foreach (var contact in dirtyInstitution.InstitutionContacts)
        {
            var Contacts = new InstitutionContact(contact.SeqNo,
                contact.ContactType,
                contact.ContactValue,
                contact.Country);
            institution.AddContact(Contacts);
        }
        foreach (var document in dirtyInstitution.InstitutionDocuments)
        {
            var Documents = new InstitutionDocument(document.SeqNo,
                document.DocumentType,
                document.DocumentNo,
                document.IssuedBy,
                document.IssueDate,
                document.File);
            institution.AddDocument(Documents);
        }
        foreach (var contactPerson in dirtyInstitution.InstitutionContactPersons)
        {
            var instContactPerson = new InstitutionContactPerson(contactPerson.SeqNo,
                PersonExtensions.ToCleanPerson(contactPerson.Person),
                contactPerson.InstitutionDesignation);
            institution.AddInstitutionContactPerson(instContactPerson);
        }
        return institution;
    }

    public static Institution InstChildToClean(this DirtyInstitution dirtyInstitution, Institution cleanInstitution)
    {
        foreach (var address in dirtyInstitution.InstitutionAddresses)
        {
            var Addresses = new InstitutionAddress(address.AddressType,
                address.Country,
                address.Province,
                address.StateName,
                address.City,
                address.Municipality,
                address.WardNo,
                address.AddressLine1,
                address.AddressLine2
                );

            cleanInstitution.AddAddress(Addresses);
        }
        foreach (var contact in dirtyInstitution.InstitutionContacts)
        {
            var Contacts = new InstitutionContact(contact.SeqNo,
                contact.ContactType,
                contact.ContactValue,
                contact.Country);
            cleanInstitution.AddContact(Contacts);
        }
        foreach (var document in dirtyInstitution.InstitutionDocuments)
        {
            var Documents = new InstitutionDocument(document.SeqNo,
                document.DocumentType,
                document.DocumentNo,
                document.IssuedBy,
                document.IssueDate,
                document.File);
            cleanInstitution.AddDocument(Documents);
        }
        foreach (var contactPerson in dirtyInstitution.InstitutionContactPersons)
        {
            var instContactPerson = new InstitutionContactPerson(contactPerson.SeqNo,
                PersonExtensions.ToCleanPerson(contactPerson.Person),
                contactPerson.InstitutionDesignation);
            cleanInstitution.AddInstitutionContactPerson(instContactPerson);
        }
        return cleanInstitution;
    }
}
