namespace Workflow.Application.Commands.StepUserCommands.UpdateStepUser;
public record UpdateStepUserCommand : IRequest<Response<StepUserViewModel>>
{
    public Guid StepUserId { get; set; }
    public Guid UserId { get; set; }
    public UpdateStepUserCommand(Guid stepUserId, Guid userId)
    {
        StepUserId = stepUserId;
        UserId = userId;
    }
}
