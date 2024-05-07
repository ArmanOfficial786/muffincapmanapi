namespace Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.DeletePersonAddress;
public record DeletePersonAddressCommand(Guid id) : IRequest<Response<string>>;
