using AutoMapper;

namespace Security.Application.Queries.AgentQueries.GetAgentById;
public class GetAgentByIdQueryHandler : IRequestHandler<GetAgentByIdQuery, Response<AgentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAgentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<AgentViewModel>> Handle(GetAgentByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Agent>();
            AgentViewModel? agent = await repo
                .GetSingleOrDefaultAsync<AgentViewModel>(x => x.Id == request.Id && x.ToDate == null, true, cancellationToken);
            if (agent == null)
            {
                return Response<AgentViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<AgentViewModel>.SuccessResponse(agent);
        }
        catch (Exception ex)
        {
            return Response<AgentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
