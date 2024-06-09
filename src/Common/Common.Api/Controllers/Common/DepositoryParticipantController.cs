namespace Common.Api.Controllers.Common;

[ApiController]
[Route("common/[controller]")]
public class DepositoryParticipantController : ControllerBase
{
    private readonly ISender _sender;
    public DepositoryParticipantController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<DPViewModel>>>> GetDP()
    {
        return await _sender.Send(new GetDPsQuery());
    }
}
