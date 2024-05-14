using MediatR;
using Security.Application.Commands.UserCommands.CreateUser;
using Security.Application.Commands.UserCommands.DeleteUser;
using Security.Application.Commands.UserCommands.UpdateUser;
using Security.Application.Queries.UserQueries.GetAllUsers;
using Security.Application.Queries.UserQueries.GetUserById;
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

    [HttpPost("GetList")]
    public async Task<ActionResult<Response<PaginatedData<UserListViewModel>>>> Get([FromBody] GetAllUsersQuery request)
    {
        return await _sender.Send(request);
    }

    [HttpGet("{Id}")]
    public async Task<ActionResult<Response<UserViewModel>>> Get(Guid Id)
    {
        GetUserByIdQuery query = new(Id);
        return await _sender.Send(query);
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
    [HttpDelete("{Id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid Id)
    {
        DeleteUserCommand command = new(Id);
        return await _sender.Send(command);
    }
}
