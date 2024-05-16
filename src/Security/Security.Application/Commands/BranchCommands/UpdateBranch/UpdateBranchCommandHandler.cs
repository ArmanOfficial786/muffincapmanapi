using AutoMapper;
using Shared.Application.Interfaces;

namespace Security.Application.Commands.BranchCommands.UpdateBranch;
public class UpdateBranchCommandHandler : IRequestHandler<UpdateBranchCommand, Response<BranchViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public UpdateBranchCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }
    public async Task<Response<BranchViewModel>> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        try
        {
            Guid agentId = _currentUserService.AgentId ?? throw new UnauthorizedAccessException();
            var branchRepo = _unitOfWork.Repository<Branch>();
            var agentRepo = _unitOfWork.Repository<Agent>();
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();

            Branch? branch = await branchRepo.GetSingleOrDefaultAsync(x => x.Id == request.Id, false, cancellationToken);
            if (branch == null)
            {
                return Response<BranchViewModel>.FailureResponse(Errors.NotFound);
            }
            Agent? agent = await agentRepo.GetSingleOrDefaultAsync(x => x.Id == agentId, false, cancellationToken);
            if (agent == null)
            {
                return Response<BranchViewModel>.FailureResponse(Errors.AgentNotFoundForBranch);
            }

            AgentRole? agentRole = await agentRoleRepo.GetSingleOrDefaultAsync(x => x.Id == request.AgentRole, false, cancellationToken);
            if (agentRole == null)
            {
                return Response<BranchViewModel>.FailureResponse(Errors.AgentRoleNotFoundForBranch);
            }
            branch.Update(request.EngName, request.NepName, request.EngAddress, request.NepAddress, agent, agentRole);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<BranchViewModel>.SuccessResponse(_mapper.Map<BranchViewModel>(branch));

        }
        catch (Exception ex)
        {
            return Response<BranchViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
