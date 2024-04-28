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
            AgentRole? entityToUpdate = agentRoleRepo
                .GetAll(x => x.Id == request.Id, null, x => x.Role, x => x.Role.RoleModulePermissions)
                .FirstOrDefault();

            if (entityToUpdate == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            if (entityToUpdate.Role.RoleModulePermissions.Count > 0)
            {
                List<Guid> permissionsToAdd = request.RoleModulePermissions
                    .Where(x => !entityToUpdate.Role.RoleModulePermissions.Select(x => x.ModulePermissionId).Contains(x))
                    .ToList();

                if (permissionsToAdd.Count > 0)
                {
                    var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                    List<ModulePermission> permissions = modulePermissionRepo
                        .GetAll(e => permissionsToAdd.Contains(e.Id))
                        .ToList();

                    foreach (ModulePermission permission in permissions)
                    {
                        entityToUpdate.Role.AddRoleModulePermission(permission);
                    }
                }
            }

            entityToUpdate.Role.Name = request.Name;
            entityToUpdate.Role.Desc = request.Desc;

            agentRoleRepo.Update(entityToUpdate);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(entityToUpdate));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
        throw new NotImplementedException();
    }
}
