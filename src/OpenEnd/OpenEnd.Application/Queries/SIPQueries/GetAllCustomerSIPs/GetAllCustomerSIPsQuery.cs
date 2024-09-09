namespace OpenEnd.Application.Queries.SIPQueries.GetAllCustomerSIPs;
public record GetAllCustomerSIPsQuery : IRequest<Response<List<CustomerSIPViewModel>>>;
