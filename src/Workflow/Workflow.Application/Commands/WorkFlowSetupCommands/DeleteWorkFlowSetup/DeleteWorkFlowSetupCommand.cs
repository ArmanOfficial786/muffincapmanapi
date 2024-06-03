namespace Workflow.Application.Commands.WorkFlowSetupCommands.DeleteWorkFlowSetup;
public record DeleteWorkFlowSetupCommand(Guid id) : IRequest<Response<string>>;
