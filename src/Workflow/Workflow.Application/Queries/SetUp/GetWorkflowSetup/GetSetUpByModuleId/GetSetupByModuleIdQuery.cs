namespace Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpByModuleId;
public record GetSetupByModuleIdQuery(Guid moduleId) : IRequest<Response<WorkFlowSetupViewModel>>;
