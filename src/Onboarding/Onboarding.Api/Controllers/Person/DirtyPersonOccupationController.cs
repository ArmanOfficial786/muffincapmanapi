namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyPersonOccupationController : ControllerBase
{
    private readonly ISender _sender;

    public DirtyPersonOccupationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> save(
        [FromBody] CreatePersonOccupationCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Update(
        [FromBody] UpdatePersonOccupationCommand request
    )
    {
        return await _sender.Send(request);
        ;
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> Delete(Guid id)
    {
        return await _sender.Send(new DeletePersonOccupationCommand(id));
    }
}
