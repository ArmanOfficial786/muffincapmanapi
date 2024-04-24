using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Application.Queries.AgentQueries.GetAllAgents;
public record GetAllAgentsQuery : IRequest<Response<List<AgentViewModel>>>;
