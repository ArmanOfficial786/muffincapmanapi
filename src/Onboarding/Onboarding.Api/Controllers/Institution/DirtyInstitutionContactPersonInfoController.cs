namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyInstitutionContactPersonInfoController : ControllerBase
{
    private ISender _sender;

    public DirtyInstitutionContactPersonInfoController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> SaveInstitutionContactPerson([FromBody] CreateInstitutionContactPersonInfoCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{InstitutionContactPersonId}")]
    public async Task<Response<string>> DeleteInstitutionContactPersonInfo(Guid institutionContactPersonId)
    {
        return await _sender.Send(new DeleteInstitutionContactPersonInfoCommand(institutionContactPersonId));
    }
    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> UpdateInstitutionContactPerson([FromBody] UpdateInstitutionPersonInfoCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpGet]
    public async Task<ActionResult<Response<List<InstitutionContactPersonViewModel>>>> GetInstitutionContactPersonInfo([FromBody] InstitutionContactPersonByInstIdQuery request)
    {
        return await _sender.Send(request);
    }
}
