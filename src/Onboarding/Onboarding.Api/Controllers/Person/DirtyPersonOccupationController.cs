namespace Onboarding.Api.Controllers.Person;

[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyPersonOccupationController : ControllerBase
{
    private static readonly string[] s = new[]{
    "3","j","h","g",
};


    public DirtyPersonOccupationController()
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
