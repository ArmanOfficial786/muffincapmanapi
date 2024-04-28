namespace Security.Application.Commands.CompanyRoleCommands.CreateCompanyRole;
public record CreateCompanyRoleCommand(string Name, string Desc, List<Guid> RoleModulePermissions)
    : IRequest<Response<RoleViewModel>>;
