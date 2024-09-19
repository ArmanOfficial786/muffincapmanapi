

using Common.Application.Commands.PersonCommands.UpdatePersonRelatives;

namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonRelativeController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };


    public PersonRelativeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public IEnumerable<string> get()
    {
        return s;
    }

    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonRelatives([FromBody] UpdateKYCPersonRelativesCommand request)
    {
        return await _sender.Send(request);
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
