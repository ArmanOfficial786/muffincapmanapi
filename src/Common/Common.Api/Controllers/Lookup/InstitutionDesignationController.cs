namespace Common.Api.Controllers.Lookup;
[ApiController]
[Route("lookup/[controller]")]
//[Authorize]
public class InstitutionDesignationController : ControllerBase
{
    private readonly ISender _sender;
    public InstitutionDesignationController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<Response<List<InstitutionDesignationViewModel>>>> Get()
    {
        return await _sender.Send(new GetInstitutionDesignationQuery());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Response<List<InstitutionDesignationViewModel>>>> GetById(Guid id)
    {
        return await _sender.Send(new GetInstitutionDesignationByIdQuery(id));
    }

    [HttpPost]
    public async Task<ActionResult<Response<InstitutionDesignationViewModel>>> save([FromBody] CreateInstitutionDesignationCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<ActionResult<Response<InstitutionDesignationViewModel>>> Update([FromBody] UpdateInstitutionDesignationCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<Response<string>>> Delete(Guid id)
    {
        return await _sender.Send(new DeleteInstitutionDesignationCommand(id));
    }
}
