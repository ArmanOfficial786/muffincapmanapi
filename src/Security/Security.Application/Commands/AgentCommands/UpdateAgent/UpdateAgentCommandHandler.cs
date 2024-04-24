using AutoMapper;
using Security.Application.ViewModels;
using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

namespace Security.Application.Commands.AgentCommands.UpdateAgent;
public class UpdateAgentCommandHandler : IRequestHandler<UpdateAgentCommand, Response<AgentViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateAgentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<AgentViewModel>> Handle(UpdateAgentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Agent>();

            Agent? entityToUpdate = await repo.GetByIdAsync(request.Id);

            if (entityToUpdate == null)
            {
                return Response<AgentViewModel>.FailureResponse(Errors.NotFound);
            }

            entityToUpdate.EngName = request.EngName;
            entityToUpdate.NepName = request.NepName;
            entityToUpdate.EngAddress = request.EngAddress;
            entityToUpdate.NepAddress = request.NepAddress;
            entityToUpdate.Pan = request.Pan;
            entityToUpdate.RegNo = request.RegNo;
            entityToUpdate.IsParent = request.IsParent;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<AgentViewModel>.SuccessResponse(_mapper.Map<AgentViewModel>(entityToUpdate));
        }
        catch (Exception ex)
        {
            return Response<AgentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
