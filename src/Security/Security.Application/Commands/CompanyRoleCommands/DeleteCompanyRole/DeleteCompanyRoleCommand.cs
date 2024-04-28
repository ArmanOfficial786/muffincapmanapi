namespace Security.Application.Commands.CompanyRoleCommands.DeleteCompanyRole;
public record DeleteCompanyRoleCommand(Guid id) : IRequest<Response<string>>;
