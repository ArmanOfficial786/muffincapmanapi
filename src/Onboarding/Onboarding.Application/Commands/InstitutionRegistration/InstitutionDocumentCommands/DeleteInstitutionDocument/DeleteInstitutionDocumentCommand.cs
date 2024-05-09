namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionDocumentCommands.DeleteInstitutionDocument;
public record DeleteInstitutionDocumentCommand(Guid id) : IRequest<Response<string>>;
