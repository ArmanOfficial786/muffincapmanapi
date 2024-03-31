 namespace Security.Api.Controllers;
[ApiController]
[Route("[controller]")]
[Authorize]
public class MenuController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public MenuController()
    {

    }

    [HttpGet(Name = "GetMenu")]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost(Name = "SaveMenu")]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut(Name = "UpdateMenu")]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete(Name = "UpdateMenu")]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}



