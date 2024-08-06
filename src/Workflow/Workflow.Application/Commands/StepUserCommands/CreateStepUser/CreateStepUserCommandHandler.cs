namespace Workflow.Application.Commands.StepUserCommands.CreateStepUser;
public class CreateStepUserCommandHandler : IRequestHandler<CreateStepUserCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateStepUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<WorkFlowStepViewModel>> Handle(CreateStepUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var userRepo = _unitOfWork.Repository<User>();
            var user = userRepo.GetById(request.UserId);
            var step = stepRepo.GetAll(x => x.Id == request.StepId && x.ToDate == null, null, x => x.Users).FirstOrDefault();
            if (user == null || step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            var users = step.Users;
            foreach (var r in users)
            {
                if (r.User == user)
                {
                    return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Custom("Given step is already assigned to this User!!"));
                }
            }
            StepUser? entity = new(step, user);
            step.AddUser(entity);
            _ = await _unitOfWork.SaveChangesAsync();
            var stepRoleVM = _mapper.Map<WorkFlowStepViewModel>(step);
            return Response<WorkFlowStepViewModel>.SuccessResponse(stepRoleVM, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
