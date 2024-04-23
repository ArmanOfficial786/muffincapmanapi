
using MediatR;
using Security.Application.Commands.AgentCommands.CreateAgent;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class AgentController : ControllerBase
{
    private readonly ISender _sender;

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public AgentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<AgentVM>>> SaveAgent(CreateAgentCommand request)
    {
        Response<AgentVM> response = await _sender.Send(request);
        return response.Success ? Created("", response) : response;
    }
    [HttpPut]
    public IEnumerable<string> UpdateAgent()
    {
        return s;
    }
    [HttpGet]
    public IEnumerable<string> GetAgent()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}

