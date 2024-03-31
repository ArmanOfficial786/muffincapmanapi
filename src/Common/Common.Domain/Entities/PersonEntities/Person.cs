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

    public virtual ICollection<PersonContactInfo> ContactInfos { get; set; }  

    public virtual ICollection<PersonBankAccount> BankAccounts { get; set; } 

    public virtual ICollection<PersonOccupation> Occupations { get; set; }  
    public virtual ICollection<PersonAddress> Addresses { get; set; } 

    public virtual Relative? Relative { get; set; }
    public Person(Guid id, string? photo, string firstName, string middleName, string lastName, GenderType gender, DateOnly? dob, string? boid, ICollection<PersonContactInfo> contactInfos, ICollection<PersonBankAccount> bankAccounts,
                    ICollection<PersonOccupation> occupations, ICollection<PersonAddress> addresses,
                    Relative? relative)
    {
        Id = id;
        Photo = photo;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Boid = boid;
        ContactInfos = contactInfos;
        BankAccounts = bankAccounts;
        Occupations = occupations;
        Addresses = addresses;
        Relative = relative;
    }
}
