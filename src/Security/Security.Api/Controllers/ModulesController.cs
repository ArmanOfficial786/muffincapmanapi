 namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class ModulesController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public ModulesController()
    {

    }

    [HttpGet(Name = "GetModules")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveModules")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateModules")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateModules")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}




