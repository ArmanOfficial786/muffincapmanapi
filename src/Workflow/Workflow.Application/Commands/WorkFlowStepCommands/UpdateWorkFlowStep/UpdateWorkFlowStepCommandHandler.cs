namespace Workflow.Application.Commands.WorkFlowStepCommands.UpdateWorkFlowStep;
internal class UpdateWorkFlowStepCommandHandler : IRequestHandler<UpdateWorkFlowStepCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateWorkFlowStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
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
            stepToUpdate.UpdateStep(request.Order, request.Name, request.Initial, request.Terminal);
            _ = await _unitOfWork.SaveChangesAsync();
            var actionVm = _mapper.Map<WorkFlowStepViewModel>(stepToUpdate);
            return Response<WorkFlowStepViewModel>.SuccessResponse(actionVm, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
