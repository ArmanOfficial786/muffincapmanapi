using Security.Domain.Entities.BaseEntities;
using Shared.Domain.Enums;

namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePerson : BaseEntity
{
    [MaxLength(30)]
    public string FirstName { get; set; }
    [MaxLength(30)]
    public string? MiddleName { get; set; }
    [MaxLength(30)]
    public string LastName { get; set; }
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string? Photo { get; set; }
    [MaxLength(16)]
    public string? Boid { get; set; }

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



}
