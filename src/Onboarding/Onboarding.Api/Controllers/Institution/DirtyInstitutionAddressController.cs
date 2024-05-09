namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")]

public class DirtyInstitutionAddressController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };
    private ISender _sender;


    public DirtyInstitutionAddressController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> SaveInstitutionAddress([FromBody] CreateInstitutionAddressCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> UpdateInstitutionAddress(long submissionNo, [FromBody] UpdateInstitutionAddressCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<String>>> Delete(Guid id)
    {
        return await _sender.Send(new DeleteInstitutionAddressCommand(id));
    }
}
