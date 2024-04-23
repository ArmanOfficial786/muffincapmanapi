using MediatR;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.RoleCommands.CreateRole;
public class CreateRoleCommand : IRequest<Response<RoleVM>>
{
    public string Name { get; init; }
    public string Desc { get; init; }
    public List<int> Branches { get; init; }
    public List<RoleModulePermissionDTO> Permissions { get; init; }

    public CreateRoleCommand(
        string name,
        string desc,
        List<int> branches,
        List<RoleModulePermissionDTO> permissions)
    {
        Name = name;
        Desc = desc;
        Branches = branches;
        Permissions = permissions;
    }
}

public record RoleModulePermissionDTO
{
    public Guid RoleId { get; init; }
    public Guid PermissionId { get; init; }
}
