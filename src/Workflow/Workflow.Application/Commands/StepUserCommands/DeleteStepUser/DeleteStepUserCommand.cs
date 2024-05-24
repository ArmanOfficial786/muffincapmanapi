namespace Workflow.Application.Commands.StepUserCommands.DeleteStepUser;
public record DeleteStepUserCommand(Guid id) : IRequest<Response<string>>;
