using AutoMapper;
using MediatR;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.AgentCommands.CreateAgent;
public class CreateAgentCommandHandler : IRequestHandler<CreateAgentCommand, Response<AgentVM>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateAgentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<AgentVM>> Handle(CreateAgentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Agent entity = new(request.EngName, request.NepName, request.EngAddress, request.NepAddress, request.Pan, request.RegNo, request.IsParent);
            var repo = _unitOfWork.Repository<Agent>();
            repo.Insert(entity);
            await _unitOfWork.SaveChangesAsync();
            AgentVM createdAgent = _mapper.Map<AgentVM>(entity);
            return Response<AgentVM>.SuccessResponse(createdAgent);
        }
        catch(Exception ex)
        {
            return Response<AgentVM>.FailureResponse(Errors.Exception(ex));
        }
    }
}
