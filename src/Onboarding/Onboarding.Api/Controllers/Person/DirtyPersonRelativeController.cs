namespace Common.Api.Controllers.Person;
[ApiController]
[Route("[controller]")]
[Authorize]
public class DirtyPersonRelativeController:ControllerBase
{

    private static readonly string[] s = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };


    public DirtyPersonRelativeController()
    {

    }
    [HttpGet(Name = "updateRelative")]
    public IEnumerable<string> get()
    {
        return s;
    }

    [HttpPut(Name = "updateRelative")]
    public IEnumerable<string> update()
    {
        return s;
    }


    [HttpPost(Name = "updateRelative")]
    public IEnumerable<string> Save()
    {
        return s;
    }

    [HttpPost(Name = "DeleteRelative")]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
