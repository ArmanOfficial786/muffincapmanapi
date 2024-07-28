using Common.Application.Queries.Filters.InstitutionFilter;

namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("common/[controller]")]
[Authorize]

public class InstitutionController : ControllerBase
{
    private readonly ISender _sender;
    public InstitutionController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<Response<List<InstitutionQueryViewModel>>> GetFilteredInstitution([FromBody] GetInstitutionSearchQuery req)
    {
        return await _sender.Send(req);
    }
}
