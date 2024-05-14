namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class DirtyPersonRelativeController : ControllerBase
{
    private readonly ISender _sender;
    public DirtyPersonRelativeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Save([FromBody] UpdateRelativeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Save([FromBody] CreatePersonRelativeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{personId}")]
    public async Task<Response<string>> DeletePerson(Guid personId)
    {
        return await _sender.Send(new DeletePersonCommand(personId));
    }


}
