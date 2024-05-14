using AutoMapper;

namespace Security.Application.Queries.AgentQueries.GetAllAgents;
internal class GetAllAgentsQueryHandler : IRequestHandler<GetAllAgentsQuery, Response<PaginatedData<AgentViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllAgentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<PaginatedData<AgentViewModel>>> Handle(GetAllAgentsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var agentRepo = _unitOfWork.Repository<Agent>();

            Filter filter = _mapper.Map<Filter>(request);
            PaginatedData<AgentViewModel> agents = await agentRepo
                .GetPaginatedListAsync<AgentViewModel>(filter, x => x.ToDate == null, cancellationToken);
            return Response<PaginatedData<AgentViewModel>>.SuccessResponse(agents);
        }
        catch (Exception ex)
        {
            return Response<PaginatedData<AgentViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }
}
