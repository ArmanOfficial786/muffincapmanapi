namespace Workflow.Application.Commands.StepUserCommands.UpdateStepUser;
internal class UpdateStepUserCommandHandler : IRequestHandler<UpdateStepUserCommand, Response<StepUserViewModel>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public UpdateStepUserCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Response<StepUserViewModel>> Handle(UpdateStepUserCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var userRepo = _unitOfWork.Repository<User>();
            var stepUserRepo = _unitOfWork.Repository<StepUser>();
            var stepRepo = _unitOfWork.Repository<WorkFlowStep>();
            var stepUserToUpdate = stepUserRepo.GetAll(x => x.Id == request.StepUserId && x.ToDate == null).FirstOrDefault();
            var User = userRepo.GetById(request.UserId);
            if (User == null || stepUserToUpdate == null)
            {
                return Response<StepUserViewModel>.FailureResponse(Errors.NotFound);
            }
            stepUserToUpdate.UpdateUser(User);

            _ = await _unitOfWork.SaveChangesAsync();
            var stepUserVM = _mapper.Map<StepUserViewModel>(stepUserToUpdate);
            return Response<StepUserViewModel>.SuccessResponse(stepUserVM, Messages.SavedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<StepUserViewModel>.FailureResponse(Errors.Exception(ex));
        }
    }
}
