using Security.Domain.Entities;
using Shared.Application.Interfaces;
using Shared.Domain.Constants;
using Shared.Domain.DTOs;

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
            Agent? entityToDelete = await repo.GetByIdAsync(request.Id);

            if (entityToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }

            repo.Delete(entityToDelete);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Response<string>.SuccessResponse("Successfully Deleted");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
