using AutoMapper;
using AutoMapper.QueryableExtensions;
using Security.Application.Queries.AgentRoleQueries.GetAllRoles;

namespace Security.Application.Queries.AgentRoleQueries.GetAllAgentRoles;
public class GetAllAgentRolesQueryHandler : IRequestHandler<GetAllAgentRolesQuery, Response<List<RoleShortViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllAgentRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<RoleShortViewModel>>> Handle(GetAllAgentRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var agentRolesRepo = _unitOfWork.Repository<AgentRole>();

            List<RoleShortViewModel> agentRoles = agentRolesRepo
                .GetAll()
                .ProjectTo<RoleShortViewModel>(_mapper.ConfigurationProvider)
                .ToList();
            return Response<List<RoleShortViewModel>>.SuccessResponse(agentRoles);
        }
        catch (Exception ex)
        {
            return Response<List<RoleShortViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
