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
    public async Task<ActionResult<Response<List<RoleListViewModel>>>> GetAgentRole()
    {
        GetAllAgentRolesQuery query = new();
        return await _sender.Send(query);
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<RoleViewModel>>> GetAgentRole(Guid Id)
    {
        GetAgentRoleByIdQuery query = new(Id);
        return await _sender.Send(query);
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> DeleteAgentRole(Guid Id)
    {
        DeleteAgentRoleCommand query = new(Id);
        return await _sender.Send(query);
    }
}
