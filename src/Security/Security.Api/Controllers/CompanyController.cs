
namespace Security.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class CompanyController : ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public CompanyController()
    {

    }
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }


}

