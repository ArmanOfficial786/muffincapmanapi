namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public record CreateCompanyRoleCommand(string Name, string Desc, List<Guid> ModulePermissions)
    : IRequest<Response<RoleViewModel>>;
