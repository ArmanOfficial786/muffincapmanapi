namespace Security.Application.Queries.UserQueries.GetAllUsers;
public record GetAllUsersQuery(
    uint pageNumber,
    uint pageSize,
    List<FilterParam>? filters,
    List<SortParam>? sortBy
) : IRequest<Response<PaginatedData<UserListViewModel>>>;
