namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class PersonContactController : ControllerBase
{
    private ISender _sender;
    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public PersonContactController(ISender sender)
    {
        _sender = sender;

    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> SavePersonContact([FromBody] CreatePersonContactCommand request)
    {
        return await _sender.Send(request);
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
