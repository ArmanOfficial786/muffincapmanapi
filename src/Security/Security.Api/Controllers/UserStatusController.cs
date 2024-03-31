namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class UserStatusController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public UserStatusController()
    {

    }

    [HttpGet(Name = "GetUserStatus")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveUserStatus")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateUserStatus")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateUserStatus")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}








