namespace Workflow.Application.Commands.StepUserCommands.DeleteStepUser;
public class DeleteStepUserCommandHandler : IRequestHandler<DeleteStepUserCommand, Response<string>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public DeleteStepUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<string>> Handle(DeleteStepUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var stepUserRepo = _unitOfWork.Repository<StepUser>();

            var userToDelete = await stepUserRepo.GetByIdAsync(request.id);
            if (userToDelete == null)
            {
                return Response<string>.FailureResponse(Errors.NotFound);
            }
            userToDelete.Terminate();
            await _unitOfWork.SaveChangesAsync();
            return Response<string>.SuccessResponse("Successfully Deleted");

        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }
}
