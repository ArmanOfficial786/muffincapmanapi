namespace Common.Api.Controllers.Common;

[ApiController]
[Route("common/[controller]")]
public class DistrictController : ControllerBase
{
    private readonly ISender _sender;

    public DistrictController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("{id}/municipality")]
    public async Task<ActionResult<Response<List<MunicipalityViewModel>>>> GetDistrict(int id)
    {
        return await _sender.Send(new GetMunicipalityByDistrictIdQuery(id));
    }
}
