using AutoMapper;
using AutoMapper.QueryableExtensions;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.DTOs;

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
        var repo = _unitOfWork.Repository<Agent>();
        List<AgentViewModel> agents = repo.GetAll().ProjectTo<AgentViewModel>(_mapper.ConfigurationProvider).ToList();
        await Task.Delay(0, cancellationToken);
        return Response<List<AgentViewModel>>.SuccessResponse(agents);
    }
}
