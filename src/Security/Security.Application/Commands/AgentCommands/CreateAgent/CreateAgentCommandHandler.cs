using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.AgentCommands.CreateAgent;
public class CreateAgentCommandHandler : IRequestHandler<CreateAgentCommand, Response<AgentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly RoleManager<Role> _roleManager;

    public CreateAgentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, RoleManager<Role> roleManager)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _roleManager = roleManager;
    }

    public async Task<Response<AgentViewModel>> Handle(CreateAgentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            CompanyRole role = default!;
            Agent entity = new(request.EngName, request.NepName, request.EngAddress, request.NepAddress, request.Pan, request.RegNo, request.IsParent, role);

            var repo = _unitOfWork.Repository<Agent>();
            repo.Insert(entity);
            await _unitOfWork.SaveChangesAsync();
            AgentViewModel createdAgent = _mapper.Map<AgentViewModel>(entity);
            return Response<AgentViewModel>.SuccessResponse(createdAgent);
        }
        catch(Exception ex)
        {
            return Response<AgentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
