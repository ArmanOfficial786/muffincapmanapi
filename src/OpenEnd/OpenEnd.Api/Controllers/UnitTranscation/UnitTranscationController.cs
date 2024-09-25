using OpenEnd.Application.Commands.UnitTransactionCommands;

namespace OpenEnd.Api.Controllers.CustomerSIP;

[ApiController]
[Route("OpenEnd/[controller]")]
[Authorize]
public class UnitTranscationController : ControllerBase
{
    private readonly ISender _sender;

    public UnitTranscationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<UnitTransactionViewModel>>> SaveUnitTarnscation(
        CreateUnitTransactionCommand request
    )
    {
        return await _sender.Send(request);
    }
}
