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
            await Task.Delay(0, cancellationToken);
            var repo = _unitOfWork.Repository<Agent>();
            Agent? agent = await repo.GetSingleOrDefaultAsync(x => x.Id == request.Id && x.ToDate == null, true, cancellationToken);
            return Response<AgentViewModel>.SuccessResponse(_mapper.Map<AgentViewModel>(agent));
        }
        catch (Exception ex)
        {
            return Response<AgentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
