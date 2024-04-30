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
            AgentRole? agentRole = agentRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (agentRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            if (request.ModulePermissions.Count > 0)
            {
                List<Guid> permissionsToAdd = request.ModulePermissions
                    .Where(x => !agentRole.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).Contains(x))
                    .ToList();

                if (permissionsToAdd.Count > 0)
                {
                    var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                    List<ModulePermission> permissions = modulePermissionRepo
                        .GetAll(e => permissionsToAdd.Contains(e.Id))
                        .ToList();

                    foreach (ModulePermission permission in permissions)
                    {
                        agentRole.Role.AddRoleModulePermission(permission);
                    }
                }
            }

            agentRole.Role.Update( request.Name, request.Desc);

            agentRoleRepo.Update(agentRole);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(agentRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
