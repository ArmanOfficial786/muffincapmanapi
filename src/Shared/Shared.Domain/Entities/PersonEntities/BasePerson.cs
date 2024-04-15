namespace Shared.Domain.Entities.PersonEntities;

public abstract class BasePerson
{
    public Guid Id { get; set; }

    public string? Photo { get; set; }

    public string FirstName { get; set; }

    public string MiddleName { get; set; }

    public string LastName { get; set; }

    public GenderType Gender { get; set; }
    public DateOnly? Dob { get; set; }

    public string? Boid { get; set; }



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



}
