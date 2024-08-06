namespace Workflow.Application.Commands.WorkFlowStepCommands.DeleteWorkflowStep;
public class DeleteWorkflowStepCommandHandler : IRequestHandler<DeleteWorkflowStepCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteWorkflowStepCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();

            var stepToDelete = await stepRepo.GetByIdAsync(request.id);
            if (stepToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            stepToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
