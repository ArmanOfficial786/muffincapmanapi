using OpenEnd.Application.Commands.CustomerUserCommands.UpdateCustomerUser;
using Shared.Domain.DTOs;

namespace OpenEnd.Api.Controllers;
[ApiController]
[Route("OpenEnd/[controller]")]
[Authorize]
public class CustomerUserController : ControllerBase
{
    private readonly ISender _sender;
    public CustomerUserController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPut]
    public async Task<ActionResult<Response<string>>> Update(UpdateCustomerUserCommand command)
    {
        return await _sender.Send(command);
    }
}
