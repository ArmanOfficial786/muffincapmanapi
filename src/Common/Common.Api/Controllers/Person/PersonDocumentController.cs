using Common.Application.Commands.PersonCommands.UpdatePersonDocuments;

namespace Common.Api.Controllers.Person;

[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonDocumentController : ControllerBase
{
    private readonly ISender _sender;

    public PersonDocumentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> UpdatePersonDocument(
        [FromBody] UpdateKYCPersonDocumentCommand request
    )
    {
        return await _sender.Send(request);
    }
}

public class HelloTest
{
    public int Id { get; set; }
    public string Name { get; set; } = "Hello";
}
