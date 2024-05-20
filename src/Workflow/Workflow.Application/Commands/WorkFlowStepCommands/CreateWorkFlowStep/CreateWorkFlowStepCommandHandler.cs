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
            var userRepo = _unitOfWork.Repository<User>();
            //var loggedUser = _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            //var entryBy = await userRepo.GetSingleOrDefaultAsync(x => x.Id == loggedUser, false, cancellationToken);
            string guidString = "AEDFF3B5-E472-4E4F-BEF8-D7F7A7B88C4C";
            Guid guid = Guid.Parse(guidString);
            var entryBy = userRepo.GetById(guid);
            var setup = setupRepo.GetAll(x => x.Module == module, null, x => x.Steps).FirstOrDefault();
            if (setup == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            WorkFlowStep? entity = new(request.Order, request.Name, false, entryBy);
            setup.AddStep(entity);
            await _unitOfWork.SaveChangesAsync();
            var stepVM = _mapper.Map<WorkFlowStepViewModel>(entity);
            return Response<WorkFlowStepViewModel>.SuccessResponse(stepVM, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
