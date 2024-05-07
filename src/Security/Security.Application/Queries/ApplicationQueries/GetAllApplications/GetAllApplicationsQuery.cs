namespace Security.Application.Queries.ApplicationQueries.GetAllApplications;
public record GetAllApplicationsQuery : IRequest<Response<List<ApplicationViewModel>>>;
