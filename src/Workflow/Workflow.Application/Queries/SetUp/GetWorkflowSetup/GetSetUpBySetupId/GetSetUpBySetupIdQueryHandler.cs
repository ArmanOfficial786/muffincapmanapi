namespace Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpBySetupId;
internal class GetSetUpBySetupIdQueryHandler : IRequestHandler<GetSetUpBySetupIdQuery, Response<WorkFlowSetupViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetSetUpBySetupIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<Response<WorkFlowSetupViewModel>> Handle(GetSetUpBySetupIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var moduleRepo = _unitOfWork.Repository<Module>();
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var setup = setupRepo.GetAll(x => x.Id == request.setUpId);
            if (setup != null)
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
