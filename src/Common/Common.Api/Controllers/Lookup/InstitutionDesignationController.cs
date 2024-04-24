namespace Common.Api.Controllers.Lookup;
[ApiController]
[Route("lookup/[controller]")]
//[Authorize]
public class InstitutionDesignationController : ControllerBase
{
    private readonly ISender _sender;
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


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
    public IEnumerable<string> save()
    {
        return s;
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
