using Onboarding.Application.Commands.PersonRegistration.PersonRelativeCommand.CreateRelative;

namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class DirtyPersonRelativeController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public DirtyPersonRelativeController(ISender sender)
    {
        _sender = sender;
    }
     
    [HttpGet]
    public IEnumerable<string> get()
    {
        return s;
    }

    [HttpPut]
    public IEnumerable<string> update()
    {
        return s;
    }


    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> Save([FromBody]CreatePersonRelativeCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
