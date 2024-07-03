namespace Workflow.Application.Queries.VerificationQueries.GetVerification;

public record GetVerificationQuery(Guid ModuleId) : IRequest<Response<List<VerificationListViewModel>>>;
