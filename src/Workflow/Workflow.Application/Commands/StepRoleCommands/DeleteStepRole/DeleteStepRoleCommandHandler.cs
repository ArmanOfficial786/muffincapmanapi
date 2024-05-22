namespace Workflow.Application.Commands.StepRoleCommands.DeleteStepRole;
public class DeleteStepRoleCommandHandler : IRequestHandler<DeleteStepRoleCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeleteStepRoleCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeleteStepRoleCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepRoleRepo = _unitOfWork.Repository<StepRole>();

            var roleToDelete = await stepRoleRepo.GetByIdAsync(request.id);
            if (roleToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            roleToDelete.Terminate();
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
