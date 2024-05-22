namespace Workflow.Application.Commands.WorkFlowSetupCommands.UpdateWorkFlowSetup;
public class UpdateWorkFlowSetupCommandHandler : IRequestHandler<UpdateWorkFlowSetupCommand, Response<WorkFlowSetupViewModel>>
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateWorkFlowSetupCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }


    public async Task<Response<WorkFlowSetupViewModel>> Handle(UpdateWorkFlowSetupCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var moduleRepo = _unitOfWork.Repository<Module>();
            var setupRepo = _unitOfWork.Repository<WorkFlowSetup>();
            var setupToUpdate = setupRepo.GetAll(x => x.Id == request.Id).SingleOrDefault();
            var module = moduleRepo.GetById(request.ModuleId);
            if (module == null || setupToUpdate == null)
            {
                return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.NotFound);
            }
            setupToUpdate.UpdateSetUp(module);
            await _unitOfWork.SaveChangesAsync();
            var setUpVm = _mapper.Map<WorkFlowSetupViewModel>(setupToUpdate);
            return Response<WorkFlowSetupViewModel>.SuccessResponse(setUpVm);
        }
        catch (Exception ex)
        {
            return Response<WorkFlowSetupViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
