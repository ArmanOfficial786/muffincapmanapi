namespace Security.Application.Queries.UserQueries.GetAllUsers;
public record GetAllUsersQuery : IRequest<Response<List<UserListViewModel>>>;
