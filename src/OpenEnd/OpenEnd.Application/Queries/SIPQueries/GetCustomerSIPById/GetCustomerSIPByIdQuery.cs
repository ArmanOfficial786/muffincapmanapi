namespace OpenEnd.Application.Queries.SIPQueries.GetCustomerSIPById;
public record GetCustomerSIPByIdQuery(Guid Id) : IRequest<Response<CustomerSIPViewModel>>;
