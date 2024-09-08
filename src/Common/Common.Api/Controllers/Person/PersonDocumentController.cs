
using Common.Application.Commands.PersonCommands.UpdatePersonDocuments;

namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonDocumentController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]{
        "3","j","h","g",
    };

    public PersonDocumentController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        return s;
    }


    [HttpPost]
    public IEnumerable<string> save()
    {
        return s;
    }

    [HttpPut]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> UpdatePersonDocument([FromBody] UpdateKYCPersonDocumentCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }

}

public class HelloTest
{
    public int Id { get; set; }
    public string Name { get; set; } = "Hello";
}
