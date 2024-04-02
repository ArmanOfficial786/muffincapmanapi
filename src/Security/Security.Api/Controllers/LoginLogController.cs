
namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class LoginLogController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public LoginLogController()
    {

    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public IEnumerable<string> save()
    {
        return s;
    } 
}

