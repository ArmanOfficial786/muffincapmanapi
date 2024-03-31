 

namespace Common.Api.Controllers.Person;

[ApiController]
[Route("[controller]")]
[Authorize]
public class PersonContactController:ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public PersonContactController()
    {

    }

    [HttpPost(Name = "SavePersonContact")]
    public IEnumerable<string> SavePersonContact()
    {
        return s;
    }
    [HttpPut(Name = "UpdatePersonContact")]
    public IEnumerable<string> UpdatePersonContact()
    {
        return s;
    }
    [HttpGet(Name = "GetPersonContact")]
    public IEnumerable<string> GetPersonContact()
    {
        return s;
    }
    [HttpDelete(Name = "DeletePersonContact")]
    public IEnumerable<string> DeletePersonContact()
    {
        return s;
    }

}
