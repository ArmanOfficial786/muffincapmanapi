namespace Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.DeletePersonContact;
public record DeletePersonContactCommand(Guid id) : IRequest<Response<string>>;
