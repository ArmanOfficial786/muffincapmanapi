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
            var setup = setupRepo.GetAll(x => x.Module == module, null, x=>x.Steps);
            if (setup == null)
            {
                return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.NotFound);
            }
            var setupVm = _mapper.Map<WorkFlowSetupViewModel>(setup);
            await Task.Delay(0);
            return Response<WorkFlowSetupViewModel>.SuccessResponse(setupVm);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
