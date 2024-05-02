using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.AgentRoleQueries.GetAllAgentRoles;
public class GetAllAgentRolesQueryHandler : IRequestHandler<GetAllAgentRolesQuery, Response<List<RoleListViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetAllAgentRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<List<RoleListViewModel>>> Handle(GetAllAgentRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var agentId = _currentUserService.AgentId ?? throw new UnauthorizedAccessException();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();

            AgentWithRolesViewModel agent = agentRepo
                .GetAll(x => x.Id == agentId, null, x => x.RolesForBranch)
                .ProjectTo<AgentWithRolesViewModel>(_mapper.ConfigurationProvider)
                .Single();
            return Response<List<RoleListViewModel>>.SuccessResponse(agent.RolesForBranch.Where(x => x.ToDate == null).ToList());
        }
        catch (Exception ex)
        {
            return Response<List<RoleListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
