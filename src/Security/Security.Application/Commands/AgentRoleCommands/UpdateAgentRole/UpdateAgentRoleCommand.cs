namespace Security.Application.Commands.AgentRoleCommands.UpdateAgentRole;
public record UpdateAgentRoleCommand(Guid Id, string Name, string Desc, List<Guid> RoleModulePermissions)
    : IRequest<Response<RoleViewModel>>;
