namespace Workflow.Application.Commands.StepRoleCommands.UpdateStepRole;
public class UpdateStepRoleCommandHandler : IRequestHandler<UpdateStepRoleCommand, Response<StepRoleViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateStepRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<StepRoleViewModel>> Handle(UpdateStepRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var roleRepo = _unitOfWork.Repository<Role>();
            var stepRoleRepo = _unitOfWork.Repository<StepRole>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var stepRoleToUpdate = stepRoleRepo.GetAll(x => x.Id == request.StepRoleId && x.ToDate == null).FirstOrDefault();
            var role = roleRepo.GetById(request.RoleId);
            if (role == null || stepRoleToUpdate == null)
            {
                return Response<StepRoleViewModel>.FailureResponse(Errors.NotFound);
            }
            stepRoleToUpdate.UpdateRole(role);

            _ = await _unitOfWork.SaveChangesAsync();
            var stepRoleVM = _mapper.Map<StepRoleViewModel>(stepRoleToUpdate);
            return Response<StepRoleViewModel>.SuccessResponse(stepRoleVM, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<StepRoleViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
