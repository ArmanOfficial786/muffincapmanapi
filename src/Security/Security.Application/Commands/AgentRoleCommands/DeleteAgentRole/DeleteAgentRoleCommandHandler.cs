namespace Security.Application.Commands.AgentRoleCommands.DeleteAgentRole;
public class DeleteAgentRoleCommandHandler : IRequestHandler<DeleteAgentRoleCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteAgentRoleCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteAgentRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var agentRoleRepo = _unitOfWork.Repository<AgentRole>();
            AgentRole? agentRole = await agentRoleRepo.GetByIdAsync(request.id);
            if (agentRole == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }

            agentRole.Terminate();
            agentRoleRepo.Update(agentRole);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
