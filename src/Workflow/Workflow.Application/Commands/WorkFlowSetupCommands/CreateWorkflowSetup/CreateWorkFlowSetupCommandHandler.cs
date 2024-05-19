namespace Workflow.Application.Commands.WorkFlowSetupCommands.CreateWorkflowSetup;
public class CreateWorkFlowSetupCommandHandler : IRequestHandler<CreateWorkFlowSetupCommand, Response<WorkFlowSetupViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;

    public CreateWorkFlowSetupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<WorkFlowSetupViewModel>> Handle(CreateWorkFlowSetupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var moduleRepo = _unitOfWork.Repository<Module>();
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var userRepo = _unitOfWork.Repository<User>();
            var module = moduleRepo.GetById(request.ModuleId);
            var loggedUser = _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            User? entryBy = await userRepo.GetSingleOrDefaultAsync(x => x.Id == loggedUser, false, cancellationToken);
            if (module == null)
            {
                return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.NotFound);
            }
            var existingModule = setupRepo.GetAll(x => x.Module == module);
            if (existingModule != null)
            {
                //module already exist
            }
            WorkFlowSetup? entity = new(module, entryBy);
            setupRepo.Insert(entity);
            await _unitOfWork.SaveChangesAsync();
            var setupVm = _mapper.Map<WorkFlowSetupViewModel>(entity);
            return Response<WorkFlowSetupViewModel>.SuccessResponse(setupVm, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
