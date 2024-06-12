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
    [HttpGet]
    public async Task<ActionResult<Response<List<MunicipalityViewModel>>>> GetMunicipality()
    {
        return await _sender.Send(new GetMunicipalityQuery());
    }
    [HttpGet("province/{id}/municipalities")]
    public async Task<ActionResult<Response<List<MunicipalityViewModel>>>> GetMunicipalityById(int id)
    {
        return await _sender.Send(new GetMunicipalityByIdQuery(id));
    }
}
