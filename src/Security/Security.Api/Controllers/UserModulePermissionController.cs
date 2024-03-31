
namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class UserModulePermissionController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public UserModulePermissionController()
    {

    }

    [HttpGet(Name = "GetUserModulePermission")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveUserModulePermission")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateUserModulePermission")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateUserModulePermission")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}






