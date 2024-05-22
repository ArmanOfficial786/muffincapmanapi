namespace Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
public class UpdateStepRoleCommandHandler : IRequestHandler<UpdateStepRoleCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public UpdateStepRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<WorkFlowStepViewModel>> Handle(UpdateStepRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var roleRepo = _unitOfWork.Repository<Role>();
            var stepRoleRepo = _unitOfWork.Repository<StepRole>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var userRepo = _unitOfWork.Repository<User>();
            var step = stepRepo.GetAll(x => x.Id == request.StepId && x.ToDate == null, null, x => x.Roles).FirstOrDefault();
            var stepRole = stepRoleRepo.GetAll(x => x.Id == request.StepRoleId && x.ToDate == null).FirstOrDefault();
            var role = roleRepo.GetById(request.RoleId);
            if (role == null || step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            if (stepRole == null)
            {
                StepRole? entity = new(role);
                step.AddRole(entity);
            }
            else
            {
                var roles = step.Roles;
                foreach (var r in roles)
                {
                    if (r.Role != role)
                    {
                        r.UpdateRole(role);
                    }
                }
            }
            await _unitOfWork.SaveChangesAsync();
            var stepRoleVM = _mapper.Map<WorkFlowStepViewModel>(step);
            return Response<WorkFlowStepViewModel>.SuccessResponse(stepRoleVM, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
