using MediatR;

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
        try
        {
            var reqProcessingRepo = _unitOfWork.Repository<RequestProcessing>();
            var actionRepo = _unitOfWork.Repository<WorkFlowStepAction>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var userRepo = _unitOfWork.Repository<User>();
            var modulereqRepo = _unitOfWork.Repository<ModuleRequest>();
            var moduleRepo = _unitOfWork.Repository<Module>();

            var userId = _currentUserService.UserId!;
            var currentUser = userRepo.GetById(userId)!;
            var forwardUser = await userRepo.GetSingleOrDefaultAsync(x => x.Id == request.ForwardUserId, false, cancellationToken);
            var action = actionRepo.GetAll(x => x.Id == request.ActionId).SingleOrDefault();

            if (action == null)
            {
                throw new RequestProcessingException();
            }
            var moduleReq = modulereqRepo.GetAll(x => x.Id == request.RequestId, null, x => x.Verifications ).SingleOrDefault();
            if (moduleReq == null)
            {
                return Response<string>.FailureResponse(Errors.InvalidLogin);
            }
            var step = stepRepo.GetAll(x => x.Actions.Any(a => a == action), null, x => x.Actions ).SingleOrDefault()!;
            var module = await moduleRepo.GetSingleOrDefaultAsync(x => x.Code == request.ModuleCode, false, cancellationToken);
            var latest = moduleReq.Verifications.OrderByDescending(x => x.ActionDate).FirstOrDefault();
            if (latest == null)
            {
                return Response<string>.FailureResponse(Errors.InvalidLogin);
            }
            var latestStep = stepRepo.GetAll(x => x.Actions.Any(a => a == latest.Action), null, x => x.Actions).SingleOrDefault()!;
            var currentStep = (moduleReq.Module == module && latest!=null) ? latestStep : step;
            int moduleCode = (int)request.ModuleCode;
            if (currentStep.Terminal && action.ActionType == ActionType.Approve)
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
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
