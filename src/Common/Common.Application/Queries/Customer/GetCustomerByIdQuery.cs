using Common.Application.ViewModel;

namespace Common.Application.Queries.Customer;
public record GetCustomerByIdQuery(Guid id):IRequest<Response<CustomerViewModel>>;
