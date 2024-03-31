
namespace Security.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class ApplicationController : ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public ApplicationController()
    {

    } 
    [HttpGet(Name = "GetApplication")]
    public IEnumerable<string> Get()
    {
        return s;
    } 


}

