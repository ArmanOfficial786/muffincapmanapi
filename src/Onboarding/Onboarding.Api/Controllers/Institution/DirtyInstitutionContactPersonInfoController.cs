namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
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
    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> UpdateInstitutionContact([FromBody] UpdateInstitutionContactCommand request)
    {
        return await _sender.Send(request);
    } 
    [HttpDelete("{ContactId}")]
    public async Task<Response<string>> DeleteInstitutionContact(Guid contactId)
    {
        return await _sender.Send(new DeleteInstitutionContactCommand(contactId));
    }
}
