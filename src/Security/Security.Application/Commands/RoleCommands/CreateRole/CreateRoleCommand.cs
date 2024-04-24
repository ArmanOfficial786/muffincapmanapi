using MediatR;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.RoleCommands.CreateRole;
public class CreateRoleCommand : IRequest<Response<RoleViewModel>>
{
    public string Name { get; init; }
    public string Desc { get; init; }
    public List<int> Branches { get; init; }
    public List<Guid> Permissions { get; init; }
    public List<int> Agents { get; init; }

    public CreateRoleCommand(
        string name,
        string desc,
        List<int> branches,
        List<Guid> permissions,
        List<int> agents)
    {
        Name = name;
        Desc = desc;
        Branches = branches;
        Permissions = permissions;
        Agents = agents;
    }
}

//public record RoleModulePermissionDTO
//{
//    public Guid RoleId { get; init; }
//    public Guid PermissionId { get; init; }
//}
