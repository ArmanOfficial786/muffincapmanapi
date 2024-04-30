using AutoMapper;

namespace Security.Application.Commands.BranchCommands.UpdateBranch;
public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, Response<BranchViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateBranchCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<BranchViewModel>> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var branchRepo = _unitOfWork.Repository<Branch>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();

            Branch? branch = await branchRepo.GetByIdAsync(request.Id);
            if (branch == null)
            {
                return Response<BranchViewModel>.FailureResponse(Errors.NotFound);
            }
            Agent? agent = agentRepo.GetById(request.Agent);
            if (agent != null)
            {
                AgentRole? agentRole = agentRoleRepo.GetById(request.AgentRole);
                if (agentRole != null)
                {
                    branch.Update(request.EngName, request.NepName, request.EngAddress, request.NepAddress, agent, agentRole);

                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    return Response<BranchViewModel>.SuccessResponse(_mapper.Map<BranchViewModel>(branch));
                }
                else
                {
                    return Response<BranchViewModel>.FailureResponse(Errors.AgentRoleNotFoundForBranch);
                }
            }
            else
            {
                return Response<BranchViewModel>.FailureResponse(Errors.AgentNotFoundForBranch);
            }
        }
        catch (Exception ex)
        {
            return Response<BranchViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
