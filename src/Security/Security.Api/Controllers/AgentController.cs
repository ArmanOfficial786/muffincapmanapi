
namespace Security.Api.Controllers;
 
[ApiController]
[Route("[controller]")]
[Authorize]
public class AgentController : ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public AgentController()
    {

    }
    [HttpPost(Name = "SaveAgent")]
    public IEnumerable<string> SaveAgent()
    {
        return s;
    }
    [HttpPut(Name = "UpdateAgent")]
    public IEnumerable<string> UpdateAgent()
    {
        return s;
    }
    [HttpGet(Name = "GetAgent")]
    public IEnumerable<string> GetAgent()
    {
        return s;
    }
    [HttpDelete(Name = "DeleteAgent")]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}

