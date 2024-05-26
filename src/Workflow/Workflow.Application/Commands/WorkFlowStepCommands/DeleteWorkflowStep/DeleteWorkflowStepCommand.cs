namespace Workflow.Application.Commands.WorkFlowStepCommands.DeleteWorkflowStep;
public record DeleteWorkflowStepCommand(Guid id) : IRequest<Response<string>>;
