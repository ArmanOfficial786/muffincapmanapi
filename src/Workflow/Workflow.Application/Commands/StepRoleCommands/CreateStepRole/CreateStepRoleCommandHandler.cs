namespace Workflow.Application.Commands.StepRoleCommands.CreateStepRole;
public class CreateStepRoleCommandHandler : IRequestHandler<CreateStepRoleCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateStepRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<WorkFlowStepViewModel>> Handle(CreateStepRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var roleRepo = _unitOfWork.Repository<Role>();
            var stepRoleRepo = _unitOfWork.Repository<StepRole>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var userRepo = _unitOfWork.Repository<User>();
            var role = roleRepo.GetById(request.RoleId);
            var step = stepRepo.GetAll(x => x.Id == request.StepId && x.ToDate == null, null, x => x.Roles).FirstOrDefault();
            if (role == null || step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            var roles = step.Roles;
            foreach (var r in roles)
            {
                if (r.Role == role)
                {
                    return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Custom("Given step is already assigned to this Role!!"));
                }
            }
            StepRole? entity = new(step, role);
            step.AddRole(entity);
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
