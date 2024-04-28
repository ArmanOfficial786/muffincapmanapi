using Shared.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class Person : BasePerson
{


    public virtual ICollection<PersonContact> ContactInfos { get; set; } = new List<PersonContact>();

    public virtual ICollection<PersonBankAccount> BankAccounts { get; set; } = new List<PersonBankAccount>();

    public ICollection<PersonAddress> Addresses { get; set; } = new List<PersonAddress>();

    public virtual ICollection<PersonRelative> Relatives { get; set; } = new List<PersonRelative>();

    //readonly
    private readonly List<PersonOccupation> _occupation = new();

    [NotMapped]
    public IReadOnlyCollection<PersonOccupation> Occupations => _occupation.AsReadOnly();
    private readonly List<PersonDocument> _document = new();

    [NotMapped]
    public IReadOnlyCollection<PersonDocument> Documents => _document.AsReadOnly();
#pragma warning disable CS8618
    private Person() { }
    public Person(  string firstName, string middleName, string lastName, Gender gender, DateOnly? dob, string? photo, string? boid)
        : base( firstName, middleName, lastName, gender, dob, photo, boid)
    {

    }

    public void AddAddress(PersonAddress address)
    {
        Addresses.Add(address);
    }

    public void AddOccupation(PersonOccupation Occupations)
    {
        _occupation.Add(Occupations);
    }

    public void RemoveOccupation(PersonOccupation Occupations)
    {
        _occupation.Remove(Occupations);
    }



}
