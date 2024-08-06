namespace Security.Application.Commands.AgentCommands.DeleteAgent;
public class DeleteAgentCommandHandler : IRequestHandler<DeleteAgentCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteAgentCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Response<string>> Handle(DeleteAgentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var repo = _unitOfWork.Repository<Agent>();
            var agent = await repo.GetSingleOrDefaultAsync(x => x.Id == request.Id, false, cancellationToken);

            if (agent == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }

            agent.Terminate();

            _ = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
