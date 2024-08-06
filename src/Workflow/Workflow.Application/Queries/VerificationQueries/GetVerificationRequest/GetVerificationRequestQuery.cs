namespace Workflow.Application.Queries.VerificationQueries.GetVerificationRequest;

public record GetVerificationRequestQuery(Guid RequestId) : IRequest<Response<VerificationListViewModel>>;
