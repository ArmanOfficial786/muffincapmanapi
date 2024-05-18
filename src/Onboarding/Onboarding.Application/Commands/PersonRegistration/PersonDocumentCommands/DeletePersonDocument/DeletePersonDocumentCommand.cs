namespace Onboarding.Application.Commands.PersonRegistration.PersonDocumentCommands.DeletePersonDocument;
public record DeletePersonDocumentCommand(Guid id) : IRequest<Response<string>>;
