using Onboarding.Application.Commands.PersonRegistration.PersonAddressCommands.CreatePersonAddress;
using Onboarding.Application.Commands.PersonRegistration.PersonContactCommands.CreatePersonContact;
using Shared.Application.ViewModel.CommandViewModels.PersonViewModels;
using Shared.Application.ViewModel.QueryViewModels;

namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class DirtyPersonAddressController : ControllerBase
{
    private ISender _sender;

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    }; 

    public DirtyPersonAddressController(ISender sender)
    {
        _sender = sender;

    }

    [HttpPost]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> SavePersonAddress([FromBody] CreatePersonAddressCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public IEnumerable<string> UpdatePersonAddress()
    {
        return s;
    }
    [HttpGet]
    public IEnumerable<string> GetPersonAddress()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
