using MediatR;
using Security.Application.Commands.AgentRoleCommands.CreateAgentRole;
using Security.Application.Commands.AgentRoleCommands.DeleteAgentRole;
using Security.Application.Commands.AgentRoleCommands.UpdateAgentRole;
using Security.Application.Queries.AgentRoleQueries.GetAgentRoleById;
using Security.Application.Queries.AgentRoleQueries.GetAllAgentRoles;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class AgentRoleController : ControllerBase
{
    private readonly ISender _sender;
    public AgentRoleController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<RoleViewModel>>> SaveAgentRole(CreateAgentRoleCommand request)
    {
        Response<RoleViewModel> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;
    }

    [HttpPut]
    public async Task<ActionResult<Response<RoleViewModel>>> UpdateAgentRole(UpdateAgentRoleCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<RoleShortViewModel>>>> GetAgentRole()
    {
        GetAllAgentRolesQuery query = new();
        return await _sender.Send(query);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<RoleViewModel>>> GetAgentRole(Guid id)
    {
        GetAgentRoleByIdQuery query = new(id);
        return await _sender.Send(query);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> DeleteAgentRole(Guid id)
    {
        DeleteAgentRoleCommand query = new(id);
        return await _sender.Send(query);
    }
}
