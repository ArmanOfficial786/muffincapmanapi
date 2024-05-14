using MediatR;
using Security.Application.Commands.AgentCommands.CreateAgent;
using Security.Application.Commands.AgentCommands.DeleteAgent;
using Security.Application.Commands.AgentCommands.UpdateAgent;
using Security.Application.Queries.AgentQueries.GetAgentById;
using Security.Application.Queries.AgentQueries.GetAllAgents;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class AgentController : ControllerBase
{
    private readonly ISender _sender;
    public AgentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<AgentViewModel>>> SaveAgent(CreateAgentCommand request)
    {
        Response<AgentViewModel> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;
    }

    [HttpPost("GetList")]
    public async Task<ActionResult<Response<PaginatedData<AgentViewModel>>>> GetAgent([FromBody] GetAllAgentsQuery request)
    {
        return await _sender.Send(request);
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<AgentViewModel>>> GetAgent(Guid Id)
    {
        GetAgentByIdQuery query = new(Id);
        return await _sender.Send(query);
    }


    [HttpPut]
    public async Task<ActionResult<Response<AgentViewModel>>> UpdateAgent(UpdateAgentCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    {
        DeleteAgentCommand command = new(Id);
        return await _sender.Send(command);
    }
}

