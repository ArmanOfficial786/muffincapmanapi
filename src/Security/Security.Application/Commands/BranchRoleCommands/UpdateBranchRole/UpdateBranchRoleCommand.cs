namespace Security.Application.Commands.BranchRoleCommands.UpdateBranchRole;
public record UpdateBranchRoleCommand(Guid Id, string Name, string Desc, List<Guid> ModulePermissions)
    : IRequest<Response<RoleViewModel>>;
