namespace Workflow.Application.Commands.RequestProcessingCommands;
public class AddRequestProcessingCommandHandler : IRequestHandler<AddRequestProcessingCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public AddRequestProcessingCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<Response<string>> Handle(AddRequestProcessingCommand request, CancellationToken cancellationToken)
    {
        var reqProcessingRepo = _unitOfWork.Repository<RequestProcessing>();
        var actionRepo = _unitOfWork.Repository<WorkFlowStepAction>();
        var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
        var userRepo = _unitOfWork.Repository<User>();
        var modulereqRepo = _unitOfWork.Repository<ModuleRequest>();

        var userId = _currentUserService.UserId!;
        var currentUser = userRepo.GetById(userId)!;
        var forwardUser = await userRepo.GetSingleOrDefaultAsync(x => x.Id == request.ForwardUserId, false, cancellationToken);
        var action = actionRepo.GetAll(x => x.Id == request.ActionId).SingleOrDefault();
        if (action == null)
        {
            throw new RequestProcessingException();
        }
        var step = stepRepo.GetAll(x => x.Actions.Any(a => a == action), null, x => x.Actions).SingleOrDefault()!;
        var moduleReq = modulereqRepo.GetAll(x => x.Id == request.RequestId).SingleOrDefault()!;
        int moduleCode = (int)request.ModuleCode;

        if (step.Terminal && action.ActionType == ActionType.Approve)
        {
            switch (moduleCode)
            {
                case 3: //KYC
                    var evt = new TransferKYCEvent(moduleReq.ReferenceId);
                    moduleReq.AddDomainEvent(evt);
                    break;
                default: throw new RequestProcessingException();

            }
        }
        RequestProcessing? entity = new(currentUser, action, forwardUser, request.Remarks);
        moduleReq.addVerification(entity);
        await _unitOfWork.SaveChangesAsync();
        return Response<string>.SuccessResponse("Verified Successfully");
    }
}
