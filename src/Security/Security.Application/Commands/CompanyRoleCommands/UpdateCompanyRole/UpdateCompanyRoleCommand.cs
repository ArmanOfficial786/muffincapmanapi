namespace Security.Application.Commands.CompanyRoleCommands.UpdateCompanyRole;
public record UpdateCompanyRoleCommand(Guid Id, string Name, string Desc, List<Guid> ModulePermissions)
    : IRequest<Response<RoleViewModel>>;
