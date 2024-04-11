namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/[controller]")]
[Authorize]
public class DirtyPersonController : ControllerBase
{

    private static readonly string[] Summaries = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public DirtyPersonController()
    {

    }
    [HttpGet]
    public IEnumerable<string> GetPerson()
    {
        return Summaries;
    }

    [HttpPost]
    public IEnumerable<string> SavePerson()
    {
        return Summaries;
    }

    [HttpDelete]
    public IEnumerable<string> DeletePerson()
    {
        return Summaries;
    }
    [HttpPut]
    public IEnumerable<string> UpdatePerson()
    {
        return Summaries;
    }


}
