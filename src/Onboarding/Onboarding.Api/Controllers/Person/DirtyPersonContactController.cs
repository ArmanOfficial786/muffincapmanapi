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
    public async Task<ActionResult<Response<PersonQueryViewModel>>> UpdatePersonContact([FromBody] UpdatePersonContactCommand  request)
    {
        return await _sender.Send(request);
    }
    [HttpGet]
    public IEnumerable<string> GetPersonContact()
    {
        return s;
    }
    [HttpDelete("{ContactId}")]
    public async Task<Response<string>> DeletePersonContact(Guid contactId)
    {
        return await _sender.Send(new DeletePersonContactCommand(contactId));
    }

}
