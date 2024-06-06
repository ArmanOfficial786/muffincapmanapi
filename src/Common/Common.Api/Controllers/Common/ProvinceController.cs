namespace Common.Api.Controllers.Common;
[ApiController]
[Route("common/[controller]")]
public class ProvinceController : ControllerBase
{

    private readonly ISender _sender;
    public ProvinceController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public async Task<ActionResult<Response<List<ProvinceViewModel>>>> GetProvince()
    {
        return await _sender.Send(new GetProvinceQuery());
    }

    [HttpGet("country/{id}/provinces")]
    public async Task<ActionResult<Response<List<ProvinceViewModel>>>> GetProvinceByID(int id)
    {
        return await _sender.Send(new GetProvinceByIdQuery(id));
    }
}
