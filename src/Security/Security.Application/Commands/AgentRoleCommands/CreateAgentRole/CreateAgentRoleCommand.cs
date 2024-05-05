namespace Security.Application.Commands.AgentRoleCommands.CreateAgentRole;
public record CreateAgentRoleCommand(string Name, string Desc, List<Guid> ModulePermissions)
    : IRequest<Response<RoleViewModel>>;
