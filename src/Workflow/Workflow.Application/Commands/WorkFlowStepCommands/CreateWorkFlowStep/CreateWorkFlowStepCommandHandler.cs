namespace Workflow.Application.Commands.WorkFlowStepCommands.CreateWorkFlowStep;
public class CreateWorkFlowStepCommandHandler : IRequestHandler<CreateWorkFlowStepCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateWorkFlowStepCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<WorkFlowStepViewModel>> Handle(CreateWorkFlowStepCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var moduleRepo = _unitOfWork.Repository<Module>();
            var module = moduleRepo.GetById(request.ModuleId);
            var setup = setupRepo.GetAll(x => x.Module == module && x.ToDate == null, null, x => x.Steps).FirstOrDefault();
            if (setup == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            WorkFlowStep? entity = new(request.Order, request.Name, request.Initial, request.Terminal);
            setup.AddStep(entity);
            _ = await _unitOfWork.SaveChangesAsync();
            var stepVM = _mapper.Map<WorkFlowStepViewModel>(entity);
            return Response<WorkFlowStepViewModel>.SuccessResponse(stepVM, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
