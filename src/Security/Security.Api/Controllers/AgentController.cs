
namespace Security.Api.Controllers;
 
[ApiController]
[Route("security/[controller]")]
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
    [HttpPost]
    public IEnumerable<string> SaveAgent()
    {
        return s;
    }
    [HttpPut]
    public IEnumerable<string> UpdateAgent()
    {
        return s;
    }
    [HttpGet]
    public IEnumerable<string> GetAgent()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}

