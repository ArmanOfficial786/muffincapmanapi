using AutoMapper;

namespace Security.Application.Commands.AgentRoleCommands.CreateAgentRole;
public class CreateAgentRoleCommandHandler : IRequestHandler<CreateAgentRoleCommand, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateAgentRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<RoleViewModel>> Handle(CreateAgentRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            int? agentId = _currentUserService.AgentId;
            if (agentId != null)
            {
                var agentRepo = _unitOfWork.Repository<Agent>();
                Agent? agent = agentRepo.GetAll(x => x.Id == agentId, null, x => x.RolesForBranch).FirstOrDefault();

                if (agent != null)
                {
                    Role role = new(request.Name, request.Desc);
                    if (request.RoleModulePermissions.Count > 0)
                    {
                        var modulePermissionRepo = _unitOfWork.Repository<ModulePermission>();
                        IEnumerable<ModulePermission> modulePermissions = modulePermissionRepo
                            .GetAll(e => request.RoleModulePermissions.Contains(e.Id));
                        foreach (ModulePermission permission in modulePermissions)
                        {
                            role.AddRoleModulePermission(permission);
                        }
                    }
                    AgentRole agentRole = new(role);

                    var agentRoleRepo = _unitOfWork.Repository<AgentRole>();
                    agentRoleRepo.Insert(agentRole);

                    agent.AddAgentRole(agentRole);
                    agentRepo.Update(agent);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(agentRole));
                }
            }
            return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
