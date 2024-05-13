namespace Security.Application.Queries.UserQueries.GetAllUsers;
public class GetAllUsersQuery() : FilterDTO, IRequest<Response<PaginatedData<UserListViewModel>>>;
