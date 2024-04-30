using AutoMapper;

namespace Security.Application.Commands.BranchCommands.CreateBranch;
public class CreateBranchCommandHandler : IRequestHandler<CreateBranchCommand, Response<BranchViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateBranchCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<BranchViewModel>> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var branchRepo = _unitOfWork.Repository<Branch>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();

            Agent? agent = agentRepo.GetById(request.AgentId);
            if (agent != null)
            {
                AgentRole? agentRole = default;
                if (request.RoleId != null)
                {
                    agentRole = agentRoleRepo.GetById(request.RoleId);
                    if (agentRole == null)
                    {
                        return Response<BranchViewModel>.FailureResponse(Errors.AgentRoleNotFoundForBranch);
                    }
                }
                Branch branch = new(request.EngName, request.NepName, request.EngAddress, request.NepAddress, agent, false, agentRole);
                branchRepo.Insert(branch);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return Response<BranchViewModel>.SuccessResponse(_mapper.Map<BranchViewModel>(branch));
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
