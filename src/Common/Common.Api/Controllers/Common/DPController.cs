namespace Common.Api.Controllers.Common;

[ApiController]
[Route("common/[controller]")]
public class DPController : ControllerBase
{
    private readonly ISender _sender;
    public DPController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<DPViewModel>>>> GetDP()
    {
        return await _sender.Send(new GetDPsQuery());
    }
}
