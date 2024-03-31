namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public UserController()
    {

    }

    [HttpGet(Name = "GetUser")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveUser")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateUser")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateUser")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}






