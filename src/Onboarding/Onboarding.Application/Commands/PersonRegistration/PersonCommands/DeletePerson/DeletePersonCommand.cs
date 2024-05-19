namespace Onboarding.Application.Commands.PersonRegistration.PersonCommands.DeletePerson;
public record DeletePersonCommand(Guid personId) : IRequest<Response<string>>;
