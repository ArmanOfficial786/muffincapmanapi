namespace Workflow.Application.Commands.StepRoleCommands.DeleteStepRole;
public record DeleteStepRoleCommand(Guid id) : IRequest<Response<string>>;
