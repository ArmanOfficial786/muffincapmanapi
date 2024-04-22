namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonController : ControllerBase
{

    private static readonly string[] Summaries = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public PersonController()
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
