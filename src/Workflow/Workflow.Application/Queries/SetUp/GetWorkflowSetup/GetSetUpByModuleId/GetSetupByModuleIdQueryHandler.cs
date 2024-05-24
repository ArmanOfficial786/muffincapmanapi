namespace Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpByModuleId;
public class GetSetupByModuleIdQueryHandler : IRequestHandler<GetSetupByModuleIdQuery, Response<WorkFlowSetupViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetSetupByModuleIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<WorkFlowSetupViewModel>> Handle(GetSetupByModuleIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var moduleRepo = _unitOfWork.Repository<Module>();
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var module = moduleRepo.GetById(request.moduleId);
            if (module == null)
            {
                return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.NotFound);
            }
            var setup = await setupRepo.GetSingleOrDefaultAsync<WorkFlowSetupViewModel>(x => x.Module == module && x.ToDate == null, true, cancellationToken);
            if (setup == null)
            {
                return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.NotFound);
            }
            return Response<WorkFlowSetupViewModel>.SuccessResponse(setup);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
