namespace Security.Application.Queries.UserQueries.GetUserById;
public record GetUserByIdQuery(Guid Id) : IRequest<Response<UserViewModel>>;
