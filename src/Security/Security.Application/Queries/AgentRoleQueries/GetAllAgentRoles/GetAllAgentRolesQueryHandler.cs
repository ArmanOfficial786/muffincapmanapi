using AutoMapper;
using AutoMapper.QueryableExtensions;
using Security.Application.Queries.AgentRoleQueries.GetAllRoles;

namespace Security.Application.Queries.AgentRoleQueries.GetAllAgentRoles;
public class GetAllAgentRolesQueryHandler : IRequestHandler<GetAllAgentRolesQuery, Response<List<RoleViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllAgentRolesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<RoleViewModel>>> Handle(GetAllAgentRolesQuery request, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(0, cancellationToken);
            var agentRolesRepo = _unitOfWork.Repository<AgentRole>();

            List<RoleViewModel> agentRoles = agentRolesRepo
                .GetAll(null, null, x => x.Role)
                .ProjectTo<RoleViewModel>(_mapper.ConfigurationProvider)
                .ToList();
            return Response<List<RoleViewModel>>.SuccessResponse(agentRoles);
        }
        catch (Exception ex)
        {
            return Response<List<RoleViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
