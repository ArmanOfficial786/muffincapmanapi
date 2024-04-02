using Common.Domain.Entities.AddressEntities;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class Person
{
    public Guid Id { get; set; }

    public string? Photo { get; set; }

    public string FirstName { get; set; }  

    public string MiddleName { get; set; }  

    public string LastName { get; set; } 

    public GenderType Gender { get; set; }
    public DateOnly? Dob { get; set; }

    public string? Boid { get; set; }

    public virtual ICollection<PersonContactInfo> ContactInfos { get; set; } = new List<PersonContactInfo>();

    public virtual ICollection<PersonBankAccount> BankAccounts { get; set; } = new List<PersonBankAccount>();
     
    public ICollection<PersonAddress> Addresses { get; set; } = new List<PersonAddress>();
    
    public virtual ICollection<Relative> Relatives { get; set; } = new List<Relative>();

    //readonly
    private readonly List<PersonOccupation> _occupation = new();

    [NotMapped]
    public IReadOnlyCollection<PersonOccupation> Occupations => _occupation.AsReadOnly();

    public Person(Guid id, string? photo, string firstName, string middleName, string lastName, GenderType gender, DateOnly? dob, string? boid)
    {
        Id = id;
        Photo = photo;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Boid = boid;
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
