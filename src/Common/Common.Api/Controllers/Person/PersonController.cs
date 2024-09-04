using Common.Application.Commands.PersonCommands.UpdatePerson;
using Common.Application.Commands.PersonCommands.UpdatePersonAddress;
using Common.Application.Commands.PersonCommands.UpdatePersonContact;
using Common.Application.Commands.PersonCommands.UpdatePersonDocuments;
using Common.Application.Commands.PersonCommands.UpdatePersonOccupations;
using Common.Application.Queries.Filters.PersonFilter;

namespace Common.Api.Controllers.Person;
[ApiController]
[Route("common/[controller]")]
[Authorize]
public class PersonController : ControllerBase
{
    private readonly ISender _sender;
    public PersonController(ISender sender)
    {
        _sender = sender;
    }
    [HttpPost]
    public async Task<Response<List<PersonQueryViewModel>>> GetFilteredPerson([FromBody] GetPersonSearchQuery req)
    {
        return await _sender.Send(req);
    }

    [HttpPut]
    public async Task<Response<PersonQueryViewModel>> UpdatePerson([FromBody] UpdateKYCPersonCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut("Address")]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonAddress([FromBody] UpdateKYCPersonAddressCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut("Contact")]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonContact([FromBody] UpdateKYCPersonContactCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut("Document")]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonDocument([FromBody] UpdateKYCPersonDocumentCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPut("Occupation")]
    public async Task<Response<PersonQueryViewModel>> UpdatePersonOccupation([FromBody] UpdateKYCPersonOccupationCommand request)
    {
        return await _sender.Send(request);
    }
}
