using AutoMapper;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.DTOs;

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
        var repo = _unitOfWork.Repository<Agent>();
        Agent? agent = await repo.GetByIdAsync(request.Id);
        return Response<AgentViewModel>.SuccessResponse(_mapper.Map<AgentViewModel>(agent));
    }
}
