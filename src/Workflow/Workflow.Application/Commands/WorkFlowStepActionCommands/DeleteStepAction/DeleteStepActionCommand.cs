namespace Workflow.Application.Commands.WorkFlowStepActionCommands.DeleteStepAction;
public record DeleteStepActionCommand(Guid id) : IRequest<Response<string>>;
