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
            AgentRole? entityToDelete = await agentRoleRepo.GetByIdAsync(request.id);
            if (entityToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }

            entityToDelete.Terminate();
            agentRoleRepo.Update(entityToDelete);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
