namespace Common.Api.Controllers.Common;

[ApiController]
[Route("common/[controller]")]
public class MunicipalityController : ControllerBase
{
    private readonly ISender _sender;

    public MunicipalityController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{id}/ward")]
    public async Task<ActionResult<Response<List<WardViewModel>>>> GetWards(int id)
    {
        return await _sender.Send(new GetWardByMunicipalityIdQuery(id));
    }
}
