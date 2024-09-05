namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePerson : BaseEntity
{
    [MaxLength(30)]
    public string FirstName { get; set; }
    [MaxLength(30)]
    public string? MiddleName { get; set; }
    [MaxLength(30)]
    public string LastName { get; set; }
    public string FullName => FirstName + " "
        + (!String.IsNullOrEmpty(MiddleName) ? MiddleName + " " : "")
        + LastName;
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    [MaxLength(256)]
    public string? Photo { get; set; }
    [MaxLength(16)]
    public string? Boid { get; set; }
    public int Age => GetAge();
    public bool IsMinor => Age < 18;

    public BasePerson(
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
#pragma warning disable CS8618
    protected BasePerson() { }

    private int GetAge()
    {
        var dob = this.Dob;
        if (!dob.HasValue)
        {
            return 0;
        }
        else
        {
            var personDob = dob.Value;
            var currentDate = DateTime.UtcNow;
            DateOnly today = DateOnly.FromDateTime(currentDate);
            int age = today.Year - personDob.Year;
            if (today.Month < personDob.Month || (today.Month == personDob.Month && today.Day < personDob.Day))
            {
                age--;
            }
            return age;
        }
    }
}
