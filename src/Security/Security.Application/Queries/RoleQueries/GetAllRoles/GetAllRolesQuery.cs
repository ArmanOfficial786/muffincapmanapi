using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Queries.RoleQueries.GetAllRoles;
public record GetAllRolesQuery : IRequest<Response<List<RoleViewModel>>>;
