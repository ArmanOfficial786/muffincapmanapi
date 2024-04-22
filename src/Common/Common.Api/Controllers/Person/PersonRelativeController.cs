

namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonRelativeController : ControllerBase
{

    private static readonly string[] s = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };


    public PersonRelativeController()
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
