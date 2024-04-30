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
//[Authorize]
public class AgentController : ControllerBase
{
    private readonly ISender _sender;

    //private static readonly string[] s = new[]
    //{
    //    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    //};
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

    [HttpGet]
    public async Task<ActionResult<Response<List<AgentViewModel>>>> GetAgent()
    {
        return await _sender.Send(new GetAllAgentsQuery());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<AgentViewModel>>> GetAgent(int id)
    {
        GetAgentByIdQuery query = new GetAgentByIdQuery(id);
        return await _sender.Send(query);
    }


    [HttpPut]
    public async Task<ActionResult<Response<AgentViewModel>>> UpdateAgent(UpdateAgentCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> Delete(int id)
    {
        DeleteAgentCommand command = new(id);
        return await _sender.Send(command);
    }


}

