using Common.Application.Commands.Common;

namespace Common.Api.Controllers.Common;
[ApiController]
[Route("common/[controller]")]
public class ProvinceController:ControllerBase
{

    private readonly ISender _sender; 
    public ProvinceController(ISender sender) 
    {
        _sender = sender;
    }
    [HttpGet]
    public async Task<ActionResult<List<ProvinceViewModel>>> GetProvince()
    {
        return await _sender.Send(new GetProvinceQuery());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<List<ProvinceViewModel>>> GetProvinceByID(int id)
    {
        return await _sender.Send(new GetProvinceByIdQuery(id));
    }
}
