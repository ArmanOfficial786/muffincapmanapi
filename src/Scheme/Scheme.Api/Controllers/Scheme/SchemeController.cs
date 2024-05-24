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
    public IActionResult Post()
    {
        return Ok();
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
