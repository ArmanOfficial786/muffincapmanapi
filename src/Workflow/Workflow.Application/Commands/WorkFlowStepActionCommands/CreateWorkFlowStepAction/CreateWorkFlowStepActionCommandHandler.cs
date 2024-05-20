namespace Workflow.Application.Commands.WorkFlowStepActionCommands.CreateWorkFlowStepAction;
public class CreateWorkFlowStepActionCommandHandler : IRequestHandler<CreateWorkFlowStepActionCommand, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public CreateWorkFlowStepActionCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<WorkFlowStepViewModel>> Handle(CreateWorkFlowStepActionCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var userRepo = _unitOfWork.Repository<User>();
            //var loggedUser = _currentUserService.UserInfo?.Id ?? throw new UnauthorizedAccessException();
            //var entryBy = await userRepo.GetSingleOrDefaultAsync(x => x.Id == loggedUser, false, cancellationToken);
            string guidString = "AEDFF3B5-E472-4E4F-BEF8-D7F7A7B88C4C";
            Guid guid = Guid.Parse(guidString);
            var entryBy = userRepo.GetById(guid);
            var step = stepRepo.GetAll(x => x.Id == request.StepId, null, x => x.Actions).FirstOrDefault();
            var nextstep = stepRepo.GetAll(x => x.Id == request.NextStep).FirstOrDefault();
            if (nextstep == null || step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            WorkFlowStepAction? entity = new(request.Name, request.HasRemarks, request.HasDocument, nextstep, request.ActionType, entryBy);
            step.AddAction(entity);
           await _unitOfWork.SaveChangesAsync();
            var actionVm = _mapper.Map<WorkFlowStepViewModel>(step);
            return Response<WorkFlowStepViewModel>.SuccessResponse(actionVm, Messages.SavedSuccessfully);

        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
