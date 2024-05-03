namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyPersonRelativeController : ControllerBase
{

    private static readonly string[] s = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };


    public DirtyPersonRelativeController()
    {

    }
    [HttpGet]
    public IEnumerable<string> get()
    {
        return s;
    }

    [HttpPut]
    public IEnumerable<string> update()
    {
        return s;
    }


    [HttpPost]
    public IEnumerable<string> Save()
    {
        return s;
    }

    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
