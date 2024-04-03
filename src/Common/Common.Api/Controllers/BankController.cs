namespace Common.Api.Controllers;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class BankController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };


    public BankController()
    {
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return Summaries;
    }


    [HttpPost]
    public IEnumerable<string> Post()
    {
        return Summaries;
    }
    [HttpPut]
    public IEnumerable<string> Update()
    {
        return Summaries;
    }
    
    [HttpDelete(Name = "DeleteBank ")]
    public IEnumerable<string> Delete()
    {
        return Summaries;
    }
}

