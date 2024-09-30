using AutoMapper;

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

            var agent = await repo.GetSingleOrDefaultAsync(x => x.Id == request.Id, false, cancellationToken);

            if (agent == null)
            {
                return Response<AgentViewModel>.FailureResponse(Errors.NotFound);
            }

            var companyRoleRepo = _unitOfWork.Repository<CompanyRole>();
            var role = companyRoleRepo.GetAll(x => x.Id == request.RoleId, null, x => x.Role).SingleOrDefault();
            if (role == null)
            {
                return Response<AgentViewModel>.FailureResponse(Errors.RoleIsRequired);
            }

            agent.Update(request.EngName, request.NepName, request.EngAddress, request.NepAddress, request.Pan, request.ReferralCode ?? "", request.RegNo, role);

            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Response<AgentViewModel>.SuccessResponse(_mapper.Map<AgentViewModel>(agent), Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<AgentViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
