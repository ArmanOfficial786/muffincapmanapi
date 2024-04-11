namespace Shared.Domain.Entities.PersonEntities;

public class BasePerson
{
    public Guid Id { get; set; }

    public string? Photo { get; set; }

    public string FirstName { get; set; }

    public string MiddleName { get; set; }

    public string LastName { get; set; }

    public GenderType Gender { get; set; }
    public DateOnly? Dob { get; set; }

    public string? Boid { get; set; }

    public virtual ICollection<BasePersonContactInfo> ContactInfos { get; set; } = new List<BasePersonContactInfo>();

    public virtual ICollection<BasePersonBankAccount> BankAccounts { get; set; } = new List<BasePersonBankAccount>();

    public ICollection<BasePersonAddress> Addresses { get; set; } = new List<BasePersonAddress>();

    public virtual ICollection<BaseRelative> Relatives { get; set; } = new List<BaseRelative>();

    //readonly
    private readonly List<BasePersonOccupation> _occupation = new();

    [NotMapped]
    public IReadOnlyCollection<BasePersonOccupation> Occupations => _occupation.AsReadOnly();

    public BasePerson(Guid id, string? photo, string firstName, string middleName, string lastName, GenderType gender, DateOnly? dob, string? boid)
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

    public void AddAddress(BasePersonAddress address)
    {
        Addresses.Add(address);
    }

    public void AddOccupation(BasePersonOccupation Occupations)
    {
        _occupation.Add(Occupations);
    }

    public void RemoveOccupation(BasePersonOccupation Occupations)
    {
        _occupation.Remove(Occupations);
    }


}
