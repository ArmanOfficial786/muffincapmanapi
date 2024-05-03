namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class PersonContactController : ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public PersonContactController()
    {

    }

    [HttpPost]
    public IEnumerable<string> SavePersonContact()
    {
        return s;
    }
    [HttpPut]
    public IEnumerable<string> UpdatePersonContact()
    {
        return s;
    }
    [HttpGet]
    public IEnumerable<string> GetPersonContact()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> DeletePersonContact()
    {
        return s;
    }

}
