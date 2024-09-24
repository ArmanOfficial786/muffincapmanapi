namespace OpenEnd.Application.Queries.SIPCancellationQueries.GetAllSIPCancellations;
public record GetAllSIPCancellationsQuery : IRequest<Response<List<CustomerSIPViewModel>>>;
