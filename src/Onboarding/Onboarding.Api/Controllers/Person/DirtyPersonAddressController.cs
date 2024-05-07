namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
//[Authorize]
public class DirtyPersonAddressController : ControllerBase
{
    private ISender _sender;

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
    public async Task<ActionResult<Response<PersonQueryViewModel>>> UpdatePersonAddress(long submissionNo, [FromBody] UpdatePersonAddressCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpGet("{submissionNo}")]
    public async Task<ActionResult<Response<PersonQueryViewModel>>> GetPersonAddress(long submissionNo)
    {
        return await _sender.Send(new GetPersonAddressByIdQuery(submissionNo));
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<String>>> Delete(Guid id)
    {
        return await _sender.Send(new DeletePersonAddressCommand(id));
    }


}
