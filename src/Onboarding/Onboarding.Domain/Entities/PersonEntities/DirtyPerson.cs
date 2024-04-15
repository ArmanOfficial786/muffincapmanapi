
namespace Onboarding.Domain.Entities.PersonEntities;

public class DirtyPerson : BasePerson
{
    public virtual ICollection<DirtyPersonContact> ContactInfos { get; set; } = new List<DirtyPersonContact>();

    private readonly List<DirtyPersonContact> _contacts = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyPersonContact> Contacts => _contacts.AsReadOnly();

    public virtual ICollection<DirtyPersonBankAccount> BankAccounts { get; set; } = new List<DirtyPersonBankAccount>();

    public ICollection<DirtyPersonAddress> Addresses { get; set; } = new List<DirtyPersonAddress>();

    public virtual ICollection<DirtyPersonRelative> Relatives { get; set; } = new List<DirtyPersonRelative>();

    //readonly
    private readonly List<DirtyPersonOccupation> _occupation = new();

    [NotMapped]
    public IReadOnlyCollection<DirtyPersonOccupation> Occupations => _occupation.AsReadOnly();

    public DirtyPerson(Guid id, string? photo, string firstName, string middleName, string lastName, GenderType gender, DateOnly? dob, string? boid)
        : base(id, photo, firstName, middleName, lastName, gender, dob, boid)
    {

    }

    public void AddContact(DirtyPersonContact contact)
    {
        _contacts.Add(contact);
    }

    public void AddAddress(DirtyPersonAddress address)
    {
        Addresses.Add(address);
    }

    public void AddOccupation(DirtyPersonOccupation Occupations)
    {
        _occupation.Add(Occupations);
    }

    public void RemoveOccupation(DirtyPersonOccupation Occupations)
    {
        _occupation.Remove(Occupations);
    }


}
