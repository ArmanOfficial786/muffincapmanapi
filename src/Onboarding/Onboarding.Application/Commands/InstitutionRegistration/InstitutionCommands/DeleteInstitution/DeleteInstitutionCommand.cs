namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionCommands.DeleteInstitution;
public record DeleteInstitutionCommand(Guid institutionId) : IRequest<Response<string>>;
