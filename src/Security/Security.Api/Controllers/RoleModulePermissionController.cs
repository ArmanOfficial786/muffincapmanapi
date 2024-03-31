namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class RoleModulePermissionController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public RoleModulePermissionController()
    {

    }

    [HttpGet(Name = "GetRoleModulePermission")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveRoleModulePermission")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateRoleModulePermission")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateRoleModulePermission")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}






