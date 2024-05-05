namespace Security.Application.Commands.UserModulePermissionCommands.AddUserModulePermission;
public record AddUserModulePermissionCommand(Guid UserId, List<Guid> ModulePermissions)
    : IRequest<Response<UserViewModel>>;
