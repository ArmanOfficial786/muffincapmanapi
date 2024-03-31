
namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class LoginLogController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public LoginLogController()
    {

    }

    [HttpGet(Name = "GetLoginLog")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveLoginLog")]
    public IEnumerable<string> save()
    {
        return s;
    } 
}

