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

            Agent agent = agentRepo
                .GetAll(x => x.Id == agentId, null, x => x.RolesForBranch)
                .Single();

            var roles = agent.RolesForBranch.ToList();

            for (int i = 0; i < roles.Count; i++)
            {
                roles[i] = agentRoleRepo.GetAll(x => x.Id == roles[i].Id && x.ToDate == null, null, x => x.Role).Single();
            }

            //var gg = agent.RolesForBranch.AsQueryable();
            //var hh = gg.ProjectTo<RoleListViewModel>(_mapper.ConfigurationProvider);
            //var ii = hh.ToList();

            //List<RoleListViewModel> agentRoles = agentRepo
            //    .GetAll(x => x.Id == agentId, null, x => x.RolesForBranch)
            //    .Single()
            //    .RolesForBranch
            //    .AsQueryable()
            //    .ProjectTo<RoleListViewModel>(_mapper.ConfigurationProvider)
            //    .ToList();

            //agentRolesRepo
            //.GetAll()
            //.ProjectTo<RoleListViewModel>(_mapper.ConfigurationProvider)
            //.ToList();
            return Response<List<RoleListViewModel>>.SuccessResponse(_mapper.Map<List<RoleListViewModel>>(roles));
        }
        catch (Exception ex)
        {
            return Response<List<RoleListViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
