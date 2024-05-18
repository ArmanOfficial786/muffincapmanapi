namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;
public record CreatePersonCommand : IRequest<Response<PersonQueryViewModel>>
{
    public long SubmissionNo { get; set; }
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Gender Gender { get; set; }
    public DateOnly? Dob { get; set; }
    public string? Photo { get; set; }
    public string? Boid { get; set; }

    public CreatePersonCommand(long submissionNo, string firstName,
        string? middleName,
        string lastName,
        Gender gender,
        DateOnly? dob,
        string? photo,
        string? boid)
    {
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
