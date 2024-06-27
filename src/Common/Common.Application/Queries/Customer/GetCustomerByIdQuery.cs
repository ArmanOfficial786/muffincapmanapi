using Shared.Application.ViewModel.QueryViewModels;

namespace Common.Application.Queries.Customer;
public record GetCustomerByIdQuery(Guid id):IRequest<Response<UserRegistrationQueryViewModel>>;
