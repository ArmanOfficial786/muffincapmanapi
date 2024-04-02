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
      

    //readonly

    private readonly List<PersonContactInfo> _contactInfos = new();
    [NotMapped]
    public IReadOnlyCollection<PersonContactInfo> contactInfo => _contactInfos.AsReadOnly();

    private readonly List<PersonBankAccount> _bankAccounts = new();
    [NotMapped]
    public IReadOnlyCollection<PersonBankAccount> bankAccount => _bankAccounts.AsReadOnly();


    private readonly List<PersonAddress> _addresses = new();
    [NotMapped]
    public IReadOnlyCollection<PersonAddress> address => _addresses.AsReadOnly();


    private readonly List<PersonOccupation> _occupations = new();

    [NotMapped]
    public IReadOnlyCollection<PersonOccupation> occupation => _occupations.AsReadOnly();

    private readonly List<Relative> _relatives = new();

    [NotMapped]
    public IReadOnlyCollection<Relative> relative => _relatives.AsReadOnly();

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
        _addresses.Add(address);
    }
    public void RemoveAddress(PersonAddress address)
    {
        address.ToDate = DateTime.UtcNow; 
    }

    public void AddOccupation(PersonOccupation Occupations)
    {
        _occupations.Add(Occupations);
    }

    public void RemoveOccupation(PersonOccupation occupation)
    {
        occupation.ToDate = DateTime.UtcNow; 
    }
    public void AddContactInfos(PersonContactInfo ContactInfo)
    {
        _contactInfos.Add(ContactInfo);
    }

    public void RemoveContactInfos(PersonContactInfo contactInfo)
    {
        contactInfo.ToDate = DateTime.UtcNow;
    } 
    public void AddBankAccounts(PersonBankAccount bankAccounts)
    {
        _bankAccounts.Add(bankAccounts);
    }

    public void RemoveBankAccounts(PersonBankAccount bankAccounts)
    {
        bankAccounts.ToDate = DateTime.UtcNow; 
    }
    public void AddRelatives(Relative Relatives)
    {
        _relatives.Add(Relatives);
    }

    public void RemoveRelatives(Relative relative)
    {
        relative.ToDate = DateTime.UtcNow; 
    }


}
