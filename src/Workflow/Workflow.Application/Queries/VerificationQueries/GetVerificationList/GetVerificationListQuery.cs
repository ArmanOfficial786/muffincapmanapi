namespace Workflow.Application.Queries.VerificationQueries.GetVerificationList;
public record GetVerificationListQuery(Guid ModuleId) : IRequest<Response<List<VerificationListViewModel>>>;
