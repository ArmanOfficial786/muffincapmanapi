namespace Workflow.Application.Commands.WorkFlowStepActionCommands.UpdateWorkFlowStepAction;
public class UpdateWorkFlowStepActionCommandHandler : IRequestHandler<UpdateWorkFlowStepActionCommand, Response<WorkFlowStepActionViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateWorkFlowStepActionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    public async Task<Response<WorkFlowStepActionViewModel>> Handle(UpdateWorkFlowStepActionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var stepActionRepo = _unitOfWork.Repository<WorkFlowStepAction>();
            var actionToUpdate = stepActionRepo.GetById(request.StepActionId);
            var nextstep = stepRepo.GetAll(x => x.Id == request.NextStep && x.ToDate == null).FirstOrDefault();
            if (nextstep == null || actionToUpdate == null)
            {
                return Response<WorkFlowStepActionViewModel>.FailureResponse(Errors.NotFound);
            }
            actionToUpdate.UpdateStepAction(request.Name, request.HasRemarks, request.HasDocument, nextstep,
                request.ActionType);
            _ = await _unitOfWork.SaveChangesAsync();
            var actionVm = _mapper.Map<WorkFlowStepActionViewModel>(actionToUpdate);
            return Response<WorkFlowStepActionViewModel>.SuccessResponse(actionVm, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepActionViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
