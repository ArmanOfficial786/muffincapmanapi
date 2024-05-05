namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPerson : BasePerson
{

    private readonly List<DirtyPersonContact> _contacts = new();

    public IReadOnlyCollection<DirtyPersonContact> Contacts => _contacts.AsReadOnly();

    private readonly List<DirtyPersonAddress> _addresses = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyPersonAddress> Addresses => _addresses.AsReadOnly();

    public readonly List<DirtyPersonRelative> _relatives = new();
    [NotMapped]
    public IReadOnlyCollection<DirtyPersonRelative> Relatives => _relatives.AsReadOnly();

    private readonly List<DirtyPersonOccupation> _occupation = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyPersonOccupation> Occupations => _occupation.AsReadOnly();

    private readonly List<DirtyPersonDocument> _document = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyPersonDocument> Documents => _document.AsReadOnly();

    public DirtyPerson(
        string firstName,
        string middleName,
        string lastName,
        Gender gender,
        DateOnly? dob,
        string? photo,
        string? boid
    ) : base(firstName, middleName, lastName, gender, dob, photo, boid)
    {
    }
#pragma warning disable CS8618
    public DirtyPerson() { } 
public void AddAddress(
        AddressType addressType,
        Country country,
        Province? province,
        string? stateName,
        string? city,
        Municipality? municipality,
        int? wardNo,
        string addressLine1,
        string? addressLine2
    )
    {
        var address = new DirtyPersonAddress(addressType, country, province, stateName, city, municipality, wardNo, addressLine1, addressLine2);
        _addresses.Add(address);
    }

    public void AddOccupation(DirtyPersonOccupation Occupation)
    {
        _occupation.Add(Occupation);
    }

    public void RemoveOccupation(DirtyPersonOccupation Occupation)
    {
        _occupation.Remove(Occupation);
    }
    public void AddContact(DirtyPersonContact contact)
    {
        _contacts.Add(contact);
    }
    public void AddDocument(DirtyPersonDocument document)
    {
        _document.Add(document);
    }
    public void AddAddresses(DirtyPersonAddress address)
    {
        _addresses.Add(address);
    } 
    
    public void AddRelative(DirtyPersonRelative relative)
    {
        _relatives.Add(relative);
    }

}
