using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Queries.AgentQueries.GetAgentById;
public record GetAgentByIdQuery(int Id) : IRequest<Response<AgentViewModel>>;
