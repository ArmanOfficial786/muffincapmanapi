namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/Registration/[controller]")] 
public class DirtyInstitutionContactController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
    };
    private readonly ISender _sender;


    public DirtyInstitutionContactController(ISender sender)
    {
        _sender = sender;
    }      
      
    [HttpGet]
    public IEnumerable<string> Get()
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
