using AutoMapper;

namespace Security.Application.Queries.AgentRoleQueries.GetAgentRoleById;
public class GetAgentRoleByIdQueryHandler : IRequestHandler<GetAgentRoleByIdQuery, Response<RoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAgentRoleByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<RoleViewModel>> Handle(GetAgentRoleByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var agentRolesRepo = _unitOfWork.Repository<AgentRole>();

            RoleViewModel? agentRole = await agentRolesRepo
                .GetSingleOrDefaultAsync<RoleViewModel>(x => x.Id == request.id && x.ToDate == null, true, cancellationToken);

            if (agentRole == null)
            {
                return Response<RoleViewModel>.FailureResponse(Errors.NotFound);
            }

            return Response<RoleViewModel>.SuccessResponse(_mapper.Map<RoleViewModel>(agentRole));
        }
        catch (Exception ex)
        {
            return Response<RoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
