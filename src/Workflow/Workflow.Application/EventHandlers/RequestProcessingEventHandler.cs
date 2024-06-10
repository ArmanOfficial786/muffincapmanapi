namespace Workflow.Application.EventHandlers;
public class RequestProcessingEventHandler : INotificationHandler<RequestProcessingEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public RequestProcessingEventHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task Handle(RequestProcessingEvent notification, CancellationToken cancellationToken)
    {
        var reqProcessingRepo = _unitOfWork.Repository<RequestProcessing>();
        var actionRepo = _unitOfWork.Repository<WorkFlowStepAction>();
        var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
        var userRepo = _unitOfWork.Repository<User>();
        var modulereqRepo = _unitOfWork.Repository<ModuleRequest>();

        var userId = _currentUserService.UserId!;
        var currentUser = userRepo.GetById(userId);
        var forwardUser = userRepo.GetSingleOrDefaultAsync(x => x.Id == notification.ForwardUserId, false, cancellationToken);
        var action = actionRepo.GetAll(x => x.Id == notification.ActionId).SingleOrDefault();
        if (action == null)
        {
            throw new RequestProcessingException();
        }
        var step = stepRepo.GetAll(x => x.Actions == action, null, x => x.Actions).SingleOrDefault()!;
        if (step.Terminal && action.ActionType == ActionType.Approve)
        {
            //transfer dirty toclean and 
        }
        var userreg = modulereqRepo.GetAll(x => x.Id == notification.RequestId).SingleOrDefault()!;
        var evnt = new TransferKYCEvent(userreg.ReferenceId); //make this switch for each module transfer
        await Task.Delay(0);
    }
}
