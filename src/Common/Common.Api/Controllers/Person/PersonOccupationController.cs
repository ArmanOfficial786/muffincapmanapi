

using Common.Application.Commands.PersonCommands.UpdatePersonOccupations;

namespace Common.Api.Controllers.Person;

[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonOccupationController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[] { "3", "j", "h", "g", };

    public PersonOccupationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonOccupation([FromBody] UpdateKYCPersonOccupationCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
