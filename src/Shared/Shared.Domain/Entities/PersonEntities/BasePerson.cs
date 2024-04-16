using System.ComponentModel.DataAnnotations;

namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePerson : BaseEntity
{ 
    public string? Photo { get; set; }

    public string FirstName { get; set; }

    public string MiddleName { get; set; }

    public string LastName { get; set; }

    public GenderType Gender { get; set; }
    public DateOnly? Dob { get; set; }
    [MaxLength(16)]
    public string? Boid { get; set; }



    public BasePerson(  string? photo, string firstName, string middleName, string lastName, GenderType gender, DateOnly? dob, string? boid)
    { 
        Photo = photo;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Boid = boid;
    }



}
