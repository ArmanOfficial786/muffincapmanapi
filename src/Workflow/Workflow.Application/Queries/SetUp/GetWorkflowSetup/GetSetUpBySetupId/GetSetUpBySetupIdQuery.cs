namespace Workflow.Application.Queries.SetUp.GetWorkflowSetup.GetSetUpBySetupId;
public record GetSetUpBySetupIdQuery(Guid setUpId) : IRequest<Response<WorkFlowSetupViewModel>>;
