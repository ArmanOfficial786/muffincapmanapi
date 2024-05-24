namespace Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;
internal class UpdateWorkFlowStepCommandValidator : IRequestHandler<UpdateWorkFlowStepCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateWorkFlowStepCommandValidator(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    public async Task<Response<WorkFlowStepViewModel>> Handle(UpdateWorkFlowStepCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var stepActionRepo = _unitOfWork.Repository<WorkFlowStepAction>();
            var stepToUpdate = stepRepo.GetById(request.StepId);
            if (stepToUpdate == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            stepToUpdate.UpdateStep(request.Order, request.Name, false);
            await _unitOfWork.SaveChangesAsync();
            var actionVm = _mapper.Map<WorkFlowStepViewModel>(stepToUpdate);
            return Response<WorkFlowStepViewModel>.SuccessResponse(actionVm, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
