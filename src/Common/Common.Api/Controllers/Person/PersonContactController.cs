using Common.Application.Commands.PersonCommands.UpdatePersonContact;

namespace Common.Api.Controllers.Person;

[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonContactController : ControllerBase
{
    private readonly ISender _sender;

    public PersonContactController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonContact(
        [FromBody] UpdateKYCPersonContactCommand request
    )
    {
        return await _sender.Send(request);
    }
}
