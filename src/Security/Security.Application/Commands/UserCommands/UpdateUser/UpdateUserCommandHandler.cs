using AutoMapper;

namespace Security.Application.Commands.UserCommands.UpdateUser;
public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Response<UserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public UpdateUserCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICurrentUserService currentUserService
    )
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<UserViewModel>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var loggedInUser = _currentUserService.UserInfo ?? throw new UnauthorizedAccessException();
            var userRepo = _unitOfWork.Repository<User>();
            var companyRepo = _unitOfWork.Repository<Company>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var agentUserRepo = _unitOfWork.Repository<AgentUser>();
            var userRoleRepo = _unitOfWork.Repository<UserRole>();
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();

            var entryBy = await userRepo
                .GetSingleOrDefaultAsync(x => x.Id == loggedInUser.Id, false, cancellationToken)
                ?? throw new UnauthorizedAccessException();

            var user = userRepo
                .GetAll(x => x.Id == request.Id, null, x => x.AgentUsers, x => x.UserRoles, x => x.UserModulePermissions)
                .Single();
            if (user == null)
            {
                return Response<UserViewModel>.FailureResponse(Errors.NotFound);
            }

            var existingRoles = userRoleRepo
                .GetAll(x => user.UserRoles.Select(x => x.Id).Contains(x.Id) && x.ToDate == null, null, x => x.Role)
                .ToList();
            var agentRoles = agentRoleRepo
                .GetAll(x => request.Roles.Contains(x.Id), null, x => x.Role)
                .ToList();

            var existingRoleIds = existingRoles.Select(x => x.Role.Id).ToList();
            var newRoleIds = agentRoles.Select(x => x.Role.Id).ToList();
            var rolesToAdd = newRoleIds.Except(existingRoleIds).ToList();
            var rolesToRemove = existingRoleIds.Except(newRoleIds).ToList();

            foreach (var id in rolesToRemove)
            {
                user.RemoveRole(id);
            }
            foreach (var id in rolesToAdd)
            {
                user.AddRole(agentRoles.Single(x => x.Role.Id == id).Role);
            }

            var modulePermissions = await modulePermissionRepo
                .GetListAsync(x => request.ModulePermissions.Contains(x.Id), null, false, cancellationToken);
            var existingModulePermissionIds = user.UserModulePermissions.Select(x => x.ModulePermissionId).ToList();
            var newModulePermissionIds = modulePermissions.Select(x => x.Id).ToList();
            var modulePermissionsToAdd = newModulePermissionIds.Except(existingModulePermissionIds).ToList();
            var modulePermissionsToRemove = existingModulePermissionIds.Except(newModulePermissionIds).ToList();

            foreach (var id in modulePermissionsToRemove)
            {
                user.RemoveModulePermission(id);
            }
            foreach (var id in modulePermissionsToAdd)
            {
                user.AddModulePermission(modulePermissions.Single(x => x.Id == id));
            }

            user.Update(request.UserName, request.FirstName, request.MiddleName, request.LastName, request.Email, request.Contact, entryBy);

            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            var userVM = _mapper.Map<UserViewModel>(user);
            foreach (var role in userVM.RoleList)
            {
                role.Id = agentRoles.Single(x => x.Role.Id == role.Id).Id;
            }
            return Response<UserViewModel>.SuccessResponse(userVM);
        }
        catch (Exception ex)
        {
            return Response<UserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
