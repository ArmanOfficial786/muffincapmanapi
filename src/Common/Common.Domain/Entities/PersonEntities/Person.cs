namespace Common.Domain.Entities.PersonEntities;

public class Person : BasePerson
{



    public virtual ICollection<PersonBankAccount> BankAccounts { get; set; } = new List<PersonBankAccount>();
    private readonly List<PersonContact> _contactInfos = new();

    public IReadOnlyCollection<PersonContact> ContactInfos => _contactInfos.AsReadOnly();

    private readonly List<PersonAddress> _addresses = new();
    [NotMapped]
    public IReadOnlyCollection<PersonAddress> Addresses => _addresses.AsReadOnly();

    public readonly List<PersonRelative> _relatives = new();
    [NotMapped]
    public IReadOnlyCollection<PersonRelative> Relatives => _relatives.AsReadOnly();

    private readonly List<PersonOccupation> _occupations = new();

    public IReadOnlyCollection<PersonOccupation> Occupations => _occupations.AsReadOnly();

    private readonly List<PersonDocument> _documents = new();
    public IReadOnlyCollection<PersonDocument> Documents => _documents.AsReadOnly();
#pragma warning disable CS8618
    private Person() { }
    public Person(string firstName, string? middleName, string lastName, Gender gender, DateOnly? dob, string? photo, string? boid)
        : base(firstName, middleName, lastName, gender, dob, photo, boid)
    {

    }

    public void AddOccupation(PersonOccupation Occupation)
    {
        _occupations.Add(Occupation);
    }

    public void AddContact(PersonContact contact)
    {
        _contactInfos.Add(contact);
    }
    public void AddDocument(PersonDocument document)
    {
        _documents.Add(document);
    }
    public void AddAddresses(PersonAddress address)
    {
        _addresses.Add(address);
    }

    public void AddRelative(PersonRelative relative)
    {
        _relatives.Add(relative);
    }

}
