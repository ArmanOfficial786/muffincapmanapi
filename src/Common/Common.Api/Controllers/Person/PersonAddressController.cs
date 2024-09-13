
using Common.Application.Commands.PersonCommands.UpdatePersonAddress;

namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonAddressController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    public PersonAddressController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public IEnumerable<string> SavePersonAddress()
    {
        return s;
    }
    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonAddress([FromBody] UpdateKYCPersonAddressCommand request)
    {
        return await _sender.Send(request);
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
