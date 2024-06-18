using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using AutoMapper;
using Common.Domain.Entities.PersonEntities;
using Shared.Domain.Entities.CommonEntities;
using Shared.Domain.Entities.LookupEntities;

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

    private readonly List<DirtyPersonOccupation> _occupations = new();

    public IReadOnlyCollection<DirtyPersonOccupation> Occupations => _occupations.AsReadOnly();

    private readonly List<DirtyPersonDocument> _documents = new();
    public IReadOnlyCollection<DirtyPersonDocument> Documents => _documents.AsReadOnly();

    public DirtyPerson(
        string firstName,
        string? middleName,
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

    public void UpdatePerson(
        string firstName,
        string? middleName,
        string lastName,
        Gender gender,
        DateOnly? dob,
        string? photo,
        string? boid
    )
    {
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Photo = photo;
        Boid = boid;
    }

    public void AddOccupation(DirtyPersonOccupation Occupation)
    {
        _occupations.Add(Occupation);
    }

    public void AddContact(DirtyPersonContact contact)
    {
        _contacts.Add(contact);
    }
    public void AddDocument(DirtyPersonDocument document)
    {
        _documents.Add(document);
    }
    public void AddAddresses(DirtyPersonAddress address)
    {
        _addresses.Add(address);
    }

    public void AddRelative(DirtyPerson relative, RelationType relationType, bool? nominiee = false)
    {
        var _relative = new DirtyPersonRelative(relative, relationType, nominiee);
        _relatives.Add(_relative);
    }

    public void RemoveRelative(DirtyPersonRelative relative)
    {
        _relatives.Remove(relative);
    }

}

public static class PersonExtensions
{
    public static Person ToCleanPerson(this DirtyPerson dirtyPerson)
    {
        Person person = new(dirtyPerson.FirstName,
            dirtyPerson.MiddleName,
            dirtyPerson.LastName,
            dirtyPerson.Gender,
            dirtyPerson.Dob,
            dirtyPerson.Photo,
            dirtyPerson.Boid
        );
        return person;
    }
    public static Person ChildToClean(this DirtyPerson dirtyPerson, Person cleanPerson)
    { 
        foreach (var address in dirtyPerson.Addresses)
        {
            var Addresses = new PersonAddress(address.AddressType,
                address.Country,
                address.Province,
                address.StateName,
                address.City,
                address.Municipality,
                address.WardNo,
                address.AddressLine1,
                address.AddressLine2);
            cleanPerson.AddAddresses(Addresses);
        }
        foreach (var contact in dirtyPerson.Contacts)
        {
            var Contacts = new PersonContact(contact.SeqNo,
                contact.ContactType,
                contact.ContactValue,
                contact.Country);
            cleanPerson.AddContact(Contacts);
        }
        foreach (var document in dirtyPerson.Documents)
        {
            var Documents = new PersonDocument(document.DocumentNo,
                document.IssuedBy,
                document.IssueDate,
                document.File,
                document.DocumentType);
            cleanPerson.AddDocument(Documents);
        }
        foreach (var occupation in dirtyPerson.Occupations)
        {
            var Occupations = new PersonOccupation(occupation.SeqNo,
                occupation.AnnualIncome,
                occupation.Occupation);
            cleanPerson.AddOccupation(Occupations);
        }
        foreach (var relative in dirtyPerson.Relatives)
        {
            var Relative = new PersonRelative(relative.Nominee,
                ToCleanPerson(relative.Relative),
                relative.RelationType);
            cleanPerson.AddRelative(Relative);

        }
        return cleanPerson;
    }
}
