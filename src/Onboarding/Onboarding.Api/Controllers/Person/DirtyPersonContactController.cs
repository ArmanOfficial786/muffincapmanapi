namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class PersonContactController : ControllerBase
{
    private ISender _sender;

    public PersonContactController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> SavePersonContact(
        [FromBody] CreatePersonContactCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> UpdatePersonContact(
        [FromBody] UpdatePersonContactCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeletePersonContact(Guid id)
    {
        return await _sender.Send(new DeletePersonContactCommand(id));
    }
}
