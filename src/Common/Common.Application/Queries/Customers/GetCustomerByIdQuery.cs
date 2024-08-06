using Common.Application.ViewModel;

namespace Common.Application.Queries.Customers;
public record GetCustomerByIdQuery(Guid id) : IRequest<Response<CustomerViewModel>>;
