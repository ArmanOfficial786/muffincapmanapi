namespace Security.Application.Queries.UserQueries.GetAllUsers;
public record GetAllUsersQuery() : FilterDTO, IRequest<Response<PaginatedData<UserListViewModel>>>;
