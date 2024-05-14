namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.UpdatePerson;
public record UpdatePersonCommand : IRequest<Response<PersonQueryViewModel>>
{
    public Guid Id { get; set; }
    public int SubmissionNo { get; set; }
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string? Photo { get; set; }
    public string? Boid { get; set; }

    public UpdatePersonCommand(Guid id, int submissionNo, string firstName,
        string? middleName,
        string lastName,
        Gender gender,
        DateOnly? dob,
        string? photo,
        string? boid)
    {
        Id = id;
        SubmissionNo = submissionNo;
        FirstName = firstName;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Photo = photo;
        Boid = boid;
    }
}
