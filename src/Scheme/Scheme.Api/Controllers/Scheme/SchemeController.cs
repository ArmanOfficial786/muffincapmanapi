

using MutualFund.Application.Commands.SchemeCommands.CreateScheme;
using MutualFund.Application.ViewModals.Scheme;

namespace MutualFund.Api.Controllers.Scheme;

public class SchemeController : ControllerBase
{
    private readonly ISender _sender;

    SchemeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpPost]
    public async Task<ActionResult<Response<SchemeViewModal>>> save([FromBody] CreateSchemeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public IActionResult Update()
    {
        return Ok();
    }
    [HttpDelete]
    public IActionResult Delete()
    {
        return Ok();
    }
}
