using System.Xml.Schema;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.AgentRoleQueries.GetAllAgentRoles;
public class GetAllAgentRolesQueryHandler : IRequestHandler<GetAllAgentRolesQuery, Response<List<RoleShortViewModel>>>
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

    public async Task<Response<List<RoleShortViewModel>>> Handle(GetAllAgentRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var agentId = _currentUserService.AgentId;
            var agentRepo = _unitOfWork.Repository<Agent>();

            Agent agent = agentRepo
                .GetAll(x => x.Id == agentId, null, x => x.RolesForBranch)
                .Single();



            var gg = agent.RolesForBranch.AsQueryable();
            var hh = gg.ProjectTo<RoleShortViewModel>(_mapper.ConfigurationProvider);
            var ii = hh.ToList();

            List<RoleShortViewModel> agentRoles = agentRepo
                .GetAll(x => x.Id == agentId, null, x => x.RolesForBranch)
                .Single()
                .RolesForBranch
                .AsQueryable()
                .ProjectTo<RoleShortViewModel>(_mapper.ConfigurationProvider)
                .ToList();

            //agentRolesRepo
            //.GetAll()
            //.ProjectTo<RoleShortViewModel>(_mapper.ConfigurationProvider)
            //.ToList();
            return Response<List<RoleShortViewModel>>.SuccessResponse(agentRoles);
        }
        catch (Exception ex)
        {
            return Response<List<RoleShortViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
