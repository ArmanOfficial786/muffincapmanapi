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
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var userRepo = _unitOfWork.Repository<User>();
            //var loggedUser = _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            //var entryBy = await userRepo.GetSingleOrDefaultAsync(x => x.Id == loggedUser, false, cancellationToken);
            string guidString = "AEDFF3B5-E472-4E4F-BEF8-D7F7A7B88C4C";
            Guid guid = Guid.Parse(guidString);
            var entryBy = userRepo.GetById(guid);
            var role = roleRepo.GetById(request.RoleId);
            var step = stepRepo.GetAll(x => x.Id == request.StepId, null, x => x.Roles).FirstOrDefault();
            if (role == null || step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            StepRole? entity = new(role);
            step.AddRole(entity);
            await _unitOfWork.SaveChangesAsync();
            var stepRoleVM = _mapper.Map<WorkFlowStepViewModel>(entity);
            return Response<WorkFlowStepViewModel>.SuccessResponse(stepRoleVM, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
