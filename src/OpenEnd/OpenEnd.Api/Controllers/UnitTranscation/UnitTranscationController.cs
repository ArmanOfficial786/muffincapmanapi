using OpenEnd.Application.Commands.UnitTranscationCommands;
using OpenEnd.Application.ViewModals.UnitTranscation;
using Shared.Domain.DTOs;

namespace OpenEnd.Api.Controllers.CustomerSIP;

[ApiController]
[Route("OpenEndUnitTranscation/[controller]")]
[Authorize]
public class UnitTranscationController : ControllerBase
{
    private readonly ISender _sender;
    public UnitTranscationController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<UnitTranscationViewModel>>> SaveUnitTarnscation(CreateUnitTranscationCommand request)
    {
        return await _sender.Send(request);
    }
}
