using Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson;
using Onboarding.Application.Commands.PersonRegistration.PersonCommands.DeletePerson;
using Onboarding.Application.Commands.PersonRegistration.PersonCommands.UpdatePerson;

namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
public class DirtyPersonController : ControllerBase
{
    private ISender _sender;

    private static readonly string[] Summaries = new[]
   {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public DirtyPersonController(ISender sender)
    {
        _sender = sender;
    }
    [HttpGet]
    public IEnumerable<string> GetPerson()
    {
        return Summaries;
    }

    [HttpPost]
    public async Task<Response<PersonQueryViewModel>> SavePerson([FromBody] CreatePersonCommand request)
    {
        return await _sender.Send(request);
    }


    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> updatePerson([FromBody] UpdatePersonCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpDelete("{personId}")]
    public async Task<Response<string>> DeletePerson(Guid personId)
    {
        return await _sender.Send(new DeletePersonCommand(personId));
    }


}
