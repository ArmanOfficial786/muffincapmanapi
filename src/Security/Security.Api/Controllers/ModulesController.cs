using MediatR;
using Security.Application.Queries.ModuleQueries.GetAllModules;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class ModulesController : ControllerBase
{
    private readonly ISender _sender;
    public ModulesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<ModuleViewModel>>>> GetModules()
    {
        GetAllModulesQuery query = new();
        return await _sender.Send(query);
    }
}




