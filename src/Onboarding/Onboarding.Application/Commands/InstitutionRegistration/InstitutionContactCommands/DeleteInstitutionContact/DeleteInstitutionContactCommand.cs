namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionContactCommands.DeleteInstitutionContact;
public record DeleteInstitutionContactCommand(Guid id) : IRequest<Response<string>>;
