using System.Threading.Tasks.Sources;
using Onboarding.Application.Queries.Person.PersonRelative;

namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyPersonRelativeController : ControllerBase
{
    private readonly ISender _sender;
    public DirtyPersonRelativeController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Save([FromBody] UpdateRelativeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Save([FromBody] CreatePersonRelativeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete]
    public async Task<Response<string>> DeletePerson([FromBody] DeletePersonRelativeCommand req)
    {
        return await _sender.Send(req);
    }
    [HttpGet]
    public async Task<ActionResult<Response<List<RelativeQueryViewModel>>>> GetRelative([FromBody]GetPersonRelativeByPersonIdQuery request)
    {
        return await (_sender.Send(request));
    }


}
