using Shared.Domain.Enums;

namespace Common.Application.Commands.PersonCommands.UpdatePerson;
public record UpdateKYCPersonCommand : IRequest<Response<PersonQueryViewModel>>
{
    public string FirstName { get; init; }
    public string? MiddleName { get; init; }
    public string LastName { get; init; }
    public Gender Gender { get; init; }
    public DateOnly Dob { get; init; }
    public string Photo { get; init; }

    public UpdateKYCPersonCommand(
        string firstname,
        string middleName,
        string lastName,
        Gender gender,
        DateOnly dob,
        string photo
    )
    {
        FirstName = firstname;
        MiddleName = middleName;
        LastName = lastName;
        Gender = gender;
        Dob = dob;
        Photo = photo;
    }
}
