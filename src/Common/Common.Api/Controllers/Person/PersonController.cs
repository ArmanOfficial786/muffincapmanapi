using Common.Application.Filter.PersonFilter;

namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonController : ControllerBase
{
    private readonly ISender _sender;
    public PersonController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<Response<List<PersonQueryViewModel>>> GetFilteredPerson([FromBody] FilterKYCCommand req)
    {
        return await _sender.Send(req);
    }


}
