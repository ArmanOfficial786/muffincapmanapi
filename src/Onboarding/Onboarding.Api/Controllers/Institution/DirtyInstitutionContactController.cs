namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyInstitutionContactController : ControllerBase
{
    private ISender _sender;

    public DirtyInstitutionContactController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> SaveInstitutionContact(
        [FromBody] CreateInstitutionContactCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> UpdateInstitutionContact(
        [FromBody] UpdateInstitutionContactCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteInstitutionContact(Guid id)
    {
        return await _sender.Send(new DeleteInstitutionContactCommand(id));
    }
}
