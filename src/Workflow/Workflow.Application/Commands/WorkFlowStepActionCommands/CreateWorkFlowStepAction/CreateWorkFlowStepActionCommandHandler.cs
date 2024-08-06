namespace Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
public class CreateWorkFlowStepActionCommandHandler : IRequestHandler<CreateWorkFlowStepActionCommand, Response<WorkFlowStepActionViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public CreateWorkFlowStepActionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<WorkFlowStepActionViewModel>> Handle(CreateWorkFlowStepActionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var step = stepRepo.GetAll(x => x.Id == request.StepId && x.ToDate == null, null, x => x.Actions).FirstOrDefault();
            var nextstep = stepRepo.GetAll(x => x.Id == request.NextStep).FirstOrDefault();
            if (nextstep == null || step == null)
            {
                return Response<WorkFlowStepActionViewModel>.FailureResponse(Errors.NotFound);
            }
            WorkFlowStepAction? entity = new(request.Name, request.HasRemarks, request.HasDocument,
                nextstep, request.ActionType);
            step.AddAction(entity);
            _ = await _unitOfWork.SaveChangesAsync();
            var actionVm = _mapper.Map<WorkFlowStepActionViewModel>(entity);
            return Response<WorkFlowStepActionViewModel>.SuccessResponse(actionVm, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepActionViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
