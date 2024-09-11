namespace Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.DeletePersonRelative;
public record DeletePersonRelativeCommand : IRequest<Response<string>>
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DeletePersonRelativeCommand(Guid id, Guid userId)
    {
        Id = id;
        UserId = userId;
    }
}
