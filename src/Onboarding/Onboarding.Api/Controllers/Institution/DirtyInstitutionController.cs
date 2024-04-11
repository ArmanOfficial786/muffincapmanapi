namespace Onboarding.Api.Controllers.Institution;

[ApiController]
[Route("onboarding/[controller]")]
[Authorize]

public class DirtyInstitutionController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
};


    public DirtyInstitutionController()
    {

    }



    [HttpGet("{id}")]
    public IEnumerable<string> Get(int id)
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
