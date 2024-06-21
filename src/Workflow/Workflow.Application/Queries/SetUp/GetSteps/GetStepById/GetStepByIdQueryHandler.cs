namespace Workflow.Application.Queries.SetUp.GetSteps.GetStepById;
public class GetStepByIdQueryHandler : IRequestHandler<GetStepByIdQuery, Response<WorkFlowStepViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetStepByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<WorkFlowStepViewModel>> Handle(GetStepByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var moduleRepo = _unitOfWork.Repository<Module>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();

            var step = stepRepo.GetAll(x => x.Id == request.setUpId && x.ToDate == null, null, x => x.Actions).SingleOrDefault();
            if (step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            await Task.Delay(0);
            var stepVm = _mapper.Map<WorkFlowStepViewModel>(step);
            return Response<WorkFlowStepViewModel>.SuccessResponse(stepVm);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
