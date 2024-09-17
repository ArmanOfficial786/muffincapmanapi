namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyPersonDocumentController : ControllerBase
{
    private readonly ISender _sender;

    public DirtyPersonDocumentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> save(
        [FromBody] CreatePersonDocumentCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Update(
        [FromBody] UpdatenstitutionDocumentCommand request
    )
    {
        return await _sender.Send(request);
        ;
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> Delete(Guid id)
    {
        return await _sender.Send(new DeletePersonDocumentCommand(id));
    }
}
