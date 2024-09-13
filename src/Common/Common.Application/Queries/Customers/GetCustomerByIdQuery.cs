using Common.Application.ViewModel;

namespace Common.Application.Queries.Customers;
public record GetCustomerByIdQuery() : IRequest<Response<CustomerViewModel>>;
