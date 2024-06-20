using Microsoft.AspNetCore.Authorization;
using MutualFund.Application.Commands.SchemeCommands.DeleteScheme;
using MutualFund.Application.ViewModels.SchemeViewModels;

namespace MutualFund.Api.Controllers.Scheme;

[ApiController]
[Route("MutualFund/[controller]")]
[Authorize]
public class SchemeController : ControllerBase
{

    private readonly ISender _sender;

    public SchemeController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<SchemeViewModel>>>> GetScheme()
    {
        return await _sender.Send(new GetAllSchemeQuery());
    }
    [HttpGet("{Id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<SchemeViewModel>>> GetScheme(Guid Id)
    {
        GetSchemeByIdQuery query = new(Id);
        return await _sender.Send(query);
    }
    [HttpPost]
    public async Task<ActionResult<Response<SchemeViewModel>>> savescheme(CreateSchemeCommand request)

    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<SchemeViewModel>>> UpdateScheme(UpdateSchemeCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete]
    public async Task<ActionResult<Response<string>>> DeleteScheme(Guid Id)
    {
        DeleteSchemeCommand command = new(Id);
        return await _sender.Send(command);
    }
}
