using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Security.Application.Queries.AgentQueries.GetAllAgents;
internal class GetAllAgentsQueryHandler : IRequestHandler<GetAllAgentsQuery, Response<List<AgentViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllAgentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<List<AgentViewModel>>> Handle(GetAllAgentsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Agent>();
            List<AgentViewModel> agents = await repo.GetListAsync<AgentViewModel>(x => x.ToDate == null, null, true, cancellationToken);
            return Response<List<AgentViewModel>>.SuccessResponse(agents);
        }
        catch (Exception ex)
        {
            return Response<List<AgentViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
