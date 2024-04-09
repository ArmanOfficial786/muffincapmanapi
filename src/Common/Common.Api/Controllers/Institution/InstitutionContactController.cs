namespace Common.Api.Controllers.Institution;

[ApiController]
[Route("common/[controller]")]
[Authorize]
public class InstitutionContactController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };


    public InstitutionContactController()
    {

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
