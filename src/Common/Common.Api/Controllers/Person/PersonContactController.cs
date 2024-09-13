

using Common.Application.Commands.PersonCommands.UpdatePersonContact;

namespace Common.Api.Controllers.Person;

[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonContactController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public PersonContactController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public IEnumerable<string> SavePersonContact()
    {
        return s;
    }
    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonContact([FromBody] UpdateKYCPersonContactCommand request)
    {
        return await _sender.Send(request);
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
