
namespace Security.Api.Controllers;
[ApiController]
[Route("security/[controller]")]
[Authorize]
public class UserModulePermissionController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public UserModulePermissionController()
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

    [HttpPut]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}






