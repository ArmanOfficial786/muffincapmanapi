using Onboarding.Application.Commands.PersonRegistration.PersonOccupationCommands.CreatePersonOccupation;

namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class DirtyPersonOccupationController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]{
    "3","j","h","g",
};


    public DirtyPersonOccupationController(ISender sender)
    {
        _sender = sender;
    }



    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> save([FromBody] CreatePersonOccupationCommand request) //CreatePersonOccupationCommand
    {
        return await _sender.Send(request);
    }

    [HttpPut]
    public IEnumerable<string> Update()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
