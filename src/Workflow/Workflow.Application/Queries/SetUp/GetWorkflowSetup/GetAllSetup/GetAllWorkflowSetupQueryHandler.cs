namespace Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetAllSetup;
public class GetAllWorkflowSetupQueryHandler : IRequestHandler<GetAllWorkflowSetupQuery, Response<List<WorkFlowSetupViewModel>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    public GetAllWorkflowSetupQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currentUserService = currentUserService;
    }

    public async Task<Response<List<WorkFlowSetupViewModel>>> Handle(GetAllWorkflowSetupQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var setUp = await setupRepo.GetListAsync<WorkFlowSetupViewModel>(x => x.ToDate == null && x.ToDate == null);
            if (setUp == null)
            {
                return Response<List<WorkFlowSetupViewModel>>.FailureResponse(Errors.NotFound);
            }
            return Response<List<WorkFlowSetupViewModel>>.SuccessResponse(setUp);
        }
        catch (Exception ex)
        {
            return Response<List<WorkFlowSetupViewModel>>.FailureResponse(Errors.Exception(ex));
        }
    }

}
