using Common.Domain.Enums;

namespace Common.Domain.Entities.PersonEntities;

public class Person
{
    public Guid Id { get; set; }

    public string? Photo { get; set; }

    public string FirstName { get; set; } = null!;

    public string MiddleName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public GenderType Gender { get; set; }
    public DateOnly? Dob { get; set; }

    public string? Boid { get; set; }

    public virtual ICollection<PersonContactInfo> ContactInfos { get; set; } = new List<PersonContactInfo>();

    public virtual ICollection<PersonBankAccount> BankAccounts { get; set; } = new List<PersonBankAccount>();

    public virtual ICollection<PersonOccupation> Occupations { get; set; } = new List<PersonOccupation>();
    public virtual ICollection<PersonAddress> Addresses { get; set; } = new List<PersonAddress>();

    public virtual Relative? Relative { get; set; }
}
