using MediatR;
using Security.Application.Commands.UserCommands.CreateUser;
using Security.Application.Commands.UserCommands.UpdateUser;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly ISender _sender;

    public UserController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpPost]
    public async Task<ActionResult<Response<UserViewModel>>> save([FromBody] CreateUserCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<UserViewModel>>> Update([FromBody] UpdateUserCommand command)
    {
        return await _sender.Send(command);
    }
    [HttpDelete]
    public IActionResult Delete()
    {
        return Ok();
    }
}






