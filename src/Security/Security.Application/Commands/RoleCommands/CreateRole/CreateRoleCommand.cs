using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.RoleCommands.CreateRole;
public class CreateRoleCommand : IRequest<Response<RoleViewModel>>
{
    public string Name { get; init; }
    public string Desc { get; init; }
    public List<Guid> Branches { get; init; }
    public List<Guid> Permissions { get; init; }
    public List<Guid> Agents { get; init; }

    public CreateRoleCommand(
        string name,
        string desc,
        List<Guid> branches,
        List<Guid> permissions,
        List<Guid> agents)
    {
        Name = name;
        Desc = desc;
        Branches = branches;
        Permissions = permissions;
        Agents = agents;
    }
}
