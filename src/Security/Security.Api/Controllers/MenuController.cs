using MediatR;
using Security.Application.Queries.MenuQueries.GetMenuForUser;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class MenuController : ControllerBase
{
    private readonly ISender _sender;
    public MenuController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<MenuViewModel>>>> GetMenus()
    {
        GetMenuForUserQuery query = new();
        return await _sender.Send(query);
    }
}



