namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyInstitutionController : ControllerBase
{
    private readonly ISender _sender;

    public DirtyInstitutionController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> SaveInstitution([FromBody] CreateInstitutionCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> Update([FromBody] UpdateInstitutionCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{InstitutionId}")]
    public async Task<Response<string>> DeleteInstitutionContact(Guid institutionId)
    {
        return await _sender.Send(new DeleteInstitutionCommand(institutionId));
    }
}
