namespace Workflow.Application.Queries.VerificationQueries.GetVerification;

public record GetVerificationRequestQuery(Guid RequestId) : IRequest<Response<VerificationListViewModel>>;
