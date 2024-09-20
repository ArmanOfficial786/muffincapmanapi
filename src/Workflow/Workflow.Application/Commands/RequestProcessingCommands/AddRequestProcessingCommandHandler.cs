using OpenEnd.Domain.Events;
using Security.Domain.Enums;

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
            if (currentUser == forwardUser)
            {
                return Response<string>.FailureResponse(Errors.Custom("Cannot Forward Current User"));
            }
            var action = actionRepo.GetAll(x => x.Id == request.ActionId, null, x => x.NextStep).SingleOrDefault();

            if (action == null)
            {
                throw new RequestProcessingException();
            }
            if (action.HasRemarks && request.Remarks == null)
            {
                return Response<string>.FailureResponse(Errors.Custom("Remarks Cannot be Null"));
            }
            var moduleReq = modulereqRepo.GetAll(x => x.Id == request.RequestId, null, x => x.Verifications, x => x.Module).SingleOrDefault();
            if (moduleReq == null)
            {
                return Response<string>.FailureResponse(Errors.InvalidAction);
            }
            var step = stepRepo.GetAll(x => x.Actions.Any(a => a == action), null, x => x.Actions).SingleOrDefault();
            if (step == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            var latest = moduleReq.Verifications.MaxBy(x => x.ActionDate);
            if (latest == null && !step.Initial)
            {
                return Response<string>.FailureResponse(Errors.InvalidAction);
            }
            if (latest != null && latest.Action.NextStep != step)
            {
                return Response<string>.FailureResponse(Errors.InvalidAction);
            }
            ModuleEnum moduleCode = moduleReq.Module.Code;
            if (action.NextStep.Terminal && action.ActionType == ActionType.Approve)
            {
                switch (moduleCode)
                {
                    case ModuleEnum.KYC:
                        var evt = new TransferKYCEvent(moduleReq.ReferenceId);
                        moduleReq.AddDomainEvent(evt);
                        break;
                    case ModuleEnum.SIPRegistration:
                        var sipRegEvnt = new ApproveSIPRegistrationEvent(moduleReq.ReferenceId);
                        moduleReq.AddDomainEvent(sipRegEvnt);
                        break;
                    default: throw new RequestProcessingException();
                }
            }
            if (action.NextStep.Terminal && action.ActionType == ActionType.Reject)
            {
                switch (moduleCode)
                {
                    case ModuleEnum.KYC:
                        var evt = new RejectUserRegistrationEvent(moduleReq.ReferenceId, request.Remarks);
                        moduleReq.AddDomainEvent(evt);
                        break;
                    case ModuleEnum.SIPRegistration:
                        var sipRegEvnt = new RejectSIPRegistrationEvent(moduleReq.ReferenceId);
                        moduleReq.AddDomainEvent(sipRegEvnt);
                        break;
                    default: throw new RequestProcessingException();
                }
            }
            RequestProcessing? entity = new(currentUser, action, forwardUser, request.Remarks);
            moduleReq.addVerification(entity);
            _ = await _unitOfWork.SaveChangesAsync();
            var enumDescription = action.ActionType.GetDescription();
            return Response<string>.SuccessResponse(enumDescription + " Successfully!!");
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
