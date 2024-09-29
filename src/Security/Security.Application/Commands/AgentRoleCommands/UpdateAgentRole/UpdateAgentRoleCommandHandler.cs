using AutoMapper;

namespace Security.Application.Commands.AgentRoleCommands.UpdateAgentRole;
public class UpdateAgentRoleCommandHandler : IRequestHandler<UpdateAgentRoleCommand, Response<RoleViewModel>>
{
    public readonly IUnitOfWork _unitOfWork;
    public readonly IMapper _mapper;
    public UpdateAgentRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<RoleViewModel>> Handle(UpdateAgentRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();
            var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
            var agentRole = agentRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (agentRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            var existingPermissionIds = agentRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).ToList();
            var permssionIdsToAdd = request.ModulePermissions.Except(existingPermissionIds).ToList();
            var permissionIdsToRemove = existingPermissionIds.Except(request.ModulePermissions).ToList();

            var permissionsToAdd = modulePermissionRepo
                        .GetAll(e => permssionIdsToAdd.Contains(e.Id))
                        .ToList();
            foreach (var permission in permissionsToAdd)
            {
                agentRole.Role.AddRoleModulePermission(permission);
            }
            foreach (var id in permissionIdsToRemove)
            {
                agentRole.Role.RemoveRoleModulePermission(id);
            }

            agentRole.Role.Update(request.Name, request.Desc);
            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(agentRole), Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
