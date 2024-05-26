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
            var setup = await setupRepo.GetSingleOrDefaultAsync<WorkFlowSetupViewModel>(x => x.Id == request.setUpId && x.ToDate == null);
            if (setup == null)
            {
                return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.NotFound);
            }
            var setupVm = _mapper.Map<WorkFlowSetupViewModel>(setup);
            return Response<WorkFlowSetupViewModel>.SuccessResponse(setup);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
