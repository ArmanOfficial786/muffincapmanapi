namespace Workflow.Application.Commands.WorkFlowStepActionCommands.DeleteStepAction;
public class DeleteStepActionCommandHandler : IRequestHandler<DeleteStepActionCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteStepActionCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteStepActionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var actionRepo = _unitOfWork.Repository<WorkFlowStepAction>();

            var actionToDelete = await actionRepo.GetByIdAsync(request.id);
            if (actionToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            actionToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
