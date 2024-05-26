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
            var step = await stepRepo.GetSingleOrDefaultAsync<WorkFlowStepViewModel>(x => x.Id == request.setUpId && x.ToDate == null);
            if (step == null)
            {
                return Response<WorkFlowStepViewModel>.FailureResponse(Errors.NotFound);
            }
            var stepVm = _mapper.Map<WorkFlowStepViewModel>(step);
            return Response<WorkFlowStepViewModel>.SuccessResponse(step);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowStepViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
