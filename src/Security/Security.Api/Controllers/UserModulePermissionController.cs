using MediatR;
using Security.Application.Commands.UserModulePermissionCommands.AddUserModulePermission;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class UserModulePermissionController : ControllerBase
{
    private readonly ISender _sender;
    public UserModulePermissionController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<UserViewModel>>> save(AddUserModulePermissionCommand request)
    {
        return await _sender.Send(request);
    }
}






