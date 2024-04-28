using AutoMapper;

namespace Security.Application.Commands.AgentRoleCommands.CreateAgentRole;
public class CreateAgentRoleCommandHandler : IRequestHandler<CreateAgentRoleCommand, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateAgentRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateAgentRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Role roleEntity = new(request.Name, request.Desc);

            if (request.RoleModulePermissions.Count > 0)
            {
                var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                IEnumerable<ModulePermission> modulePermissions = modulePermissionRepo
                    .GetAll(e => request.RoleModulePermissions.Contains(e.Id));
                foreach (ModulePermission permission in modulePermissions)
                {
                    roleEntity.AddRoleModulePermission(permission);
                }
            }

            AgentRole entity = new(roleEntity);

            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();
            agentRoleRepo.Insert(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(entity));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
