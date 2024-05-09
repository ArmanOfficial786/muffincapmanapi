using Shared.Application.ViewModel.QueryViewModels;

namespace Onboarding.Application.Queries.UserRegistrationQueries.GetAllUserRegistration;
public record GetAllUserRegistrationQuery : IRequest<Response<List<UserRegistrationQueryViewModel>>>;
