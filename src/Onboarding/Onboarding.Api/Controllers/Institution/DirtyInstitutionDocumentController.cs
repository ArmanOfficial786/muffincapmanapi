namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyInstitutionDocumentController : ControllerBase
{
    private ISender _sender;


    public DirtyInstitutionDocumentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> SaveInstitutionAddress([FromBody] CreateInstitutionDocumentCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> UpdateInstitutionAddress(long submissionNo, [FromBody] UpdateInstitutionDocumentCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<String>>> Delete(Guid id)
    {
        return await _sender.Send(new DeleteInstitutionDocumentCommand(id));
    }
}
