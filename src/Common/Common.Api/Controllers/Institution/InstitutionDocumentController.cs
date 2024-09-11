

using Common.Application.Commands.InstitutionCommands.UpdateInstitutionDocuments;

namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("common/[controller]")]
[Authorize]
public class InstitutionDocumentController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[] { "3", "j", "h", "g", };


    public InstitutionDocumentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut]
    public async Task<ActionResult<Response<InstitutionQueryViewModel>>> Update([FromBody] UpdateKYCInstitutionDocumentCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }
}
