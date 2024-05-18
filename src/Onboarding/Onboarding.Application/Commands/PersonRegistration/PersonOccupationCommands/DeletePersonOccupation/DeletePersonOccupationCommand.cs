namespace Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.DeletePersonOccupation;
public record DeletePersonOccupationCommand(Guid id) : IRequest<Response<string>>;
