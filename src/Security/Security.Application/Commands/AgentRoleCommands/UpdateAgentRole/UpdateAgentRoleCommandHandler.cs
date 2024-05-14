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
            AgentRole? agentRole = agentRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (agentRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            List<Guid> existingPermissionIds = agentRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).ToList();
            List<Guid> permssionIdsToAdd = request.ModulePermissions.Except(existingPermissionIds).ToList();
            List<Guid> permissionIdsToRemove = existingPermissionIds.Except(request.ModulePermissions).ToList();

            List<ModulePermission> permissionsToAdd = modulePermissionRepo
                        .GetAll(e => permssionIdsToAdd.Contains(e.Id))
                        .ToList();
            foreach (ModulePermission permission in permissionsToAdd)
            {
                agentRole.Role.AddRoleModulePermission(permission);
            }
            foreach (Guid id in permissionIdsToRemove)
            {
                agentRole.Role.RemoveRoleModulePermission(id);
            }

            agentRole.Role.Update(request.Name, request.Desc);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(agentRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
