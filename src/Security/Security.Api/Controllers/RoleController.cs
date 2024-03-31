namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class RoleController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public RoleController()
    {

    }

    [HttpGet(Name = "GetRole")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveRole")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateRole")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateRole")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}





