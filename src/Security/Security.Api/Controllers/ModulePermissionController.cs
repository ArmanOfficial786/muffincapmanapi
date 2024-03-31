 namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class ModulePermissionController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public ModulePermissionController()
    {

    }

    [HttpGet(Name = "GetModulePermission")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveModulePermission")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateModulePermission")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateModulePermission")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}




