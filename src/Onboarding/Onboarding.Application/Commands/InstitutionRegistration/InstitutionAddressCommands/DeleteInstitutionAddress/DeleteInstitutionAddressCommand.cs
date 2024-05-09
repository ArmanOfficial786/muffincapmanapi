namespace Onboarding.Application.Commands.InstitutionRegistration.InstitutionAddressCommands.DeleteInstitutionAddress;
public record DeleteInstitutionAddressCommand(Guid id) : IRequest<Response<string>>;
