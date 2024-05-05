using Onboarding.Application.Commands.PersonRegistration.PersonCommands.CreatePerson; 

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
    public async Task<Response<PersonQueryViewModel>> SavePerson([FromBody]CreatePersonCommand request)
    {
        return await _sender.Send(request); //CreatePersonCommand
    }

    [HttpDelete]
    public IEnumerable<string> DeletePerson()
    {
        return Summaries;
    }
    [HttpPut]
    public IEnumerable<string> UpdatePerson()
    {
        return Summaries;
    }


}
