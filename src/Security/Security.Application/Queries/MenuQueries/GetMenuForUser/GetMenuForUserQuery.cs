namespace Security.Application.Queries.MenuQueries.GetMenuForUser;
public record GetMenuForUserQuery : IRequest<Response<List<MenuViewModel>>>;
