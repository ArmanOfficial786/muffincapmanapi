namespace Workflow.Application.Commands.WorkFlowSetupCommands.DeleteWorkFlowSetup;
public class DeleteWorkFlowSetupCommandHandler : IRequestHandler<DeleteWorkFlowSetupCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    public DeleteWorkFlowSetupCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Response<string>> Handle(DeleteWorkFlowSetupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();

            var setupToDelete = await setupRepo.GetByIdAsync(request.id);
            if (setupToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            setupToDelete.Terminate();
            _ = await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}

