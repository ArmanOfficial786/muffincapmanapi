using Common.Application.Commands.PersonCommands.UpdatePerson;
using Common.Application.Queries.Filters.PersonFilter;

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
    public async Task<Response<List<PersonQueryViewModel>>> GetFilteredPerson([FromBody] GetPersonSearchQuery req)
    {
        return await _sender.Send(req);
    }

    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePerson([FromBody] UpdateKYCPersonCommand request)
    {
        return await _sender.Send(request);
    }
}
