namespace Workflow.Application.Commands.StepUserCommands.CreateStepUser;
public class CreateStepUserCommand : IRequest<Response<WorkFlowStepViewModel>>
{
    public Guid StepId { get; set; }
    public Guid UserId { get; set; }
    public CreateStepUserCommand(Guid stepId, Guid userId)
    {
        StepId = stepId;
        UserId = userId;
    }
}
