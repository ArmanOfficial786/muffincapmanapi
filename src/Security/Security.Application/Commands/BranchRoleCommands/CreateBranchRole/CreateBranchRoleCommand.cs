namespace Security.Application.Commands.BranchRoleCommands.CreateBranchRole;
public record CreateBranchRoleCommand(string Name, string Desc, List<Guid> RoleModulePermissions)
    : IRequest<Response<RoleViewModel>>;
