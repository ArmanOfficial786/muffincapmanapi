namespace Common.Api.Controllers;
[ApiController]
[Route("[controller]")]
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

    [HttpGet(Name = "GetBank")]
    public IEnumerable<string> Get()
    {
        return Summaries;
    }


    [HttpPost(Name = "saveBank")]
    public IEnumerable<string> Post()
    {
        return Summaries;
    }
    [HttpPut(Name = "UpdateBank")]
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

