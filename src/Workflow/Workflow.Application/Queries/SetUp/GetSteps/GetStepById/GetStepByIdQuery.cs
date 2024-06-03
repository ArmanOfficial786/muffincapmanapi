namespace Workflow.Application.Queries.SetUp.GetSteps.GetStepById;
public record GetStepByIdQuery(Guid setUpId) : IRequest<Response<WorkFlowStepViewModel>>;
