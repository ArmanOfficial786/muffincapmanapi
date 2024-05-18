namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class DirtyPersonController : ControllerBase
{
    private ISender _sender;
    public DirtyPersonController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<Response<PersonQueryViewModel>> SavePerson([FromBody] CreatePersonCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> updatePerson([FromBody] UpdatePersonCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{personId}")]
    public async Task<Response<string>> DeletePerson(Guid personId)
    {
        return await _sender.Send(new DeletePersonCommand(personId));
    }


}
