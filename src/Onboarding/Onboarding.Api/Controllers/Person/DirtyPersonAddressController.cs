namespace Onboarding.Api.Controllers.Person;
[ApiController]
[Route("onboarding/Registration/[controller]")]
[Authorize]
public class DirtyPersonAddressController : ControllerBase
{

    private static readonly string[] s = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    public DirtyPersonAddressController()
    {

    }
    [HttpPost]
    public IEnumerable<string> SavePersonAddress()
    {
        return s;
    }
    [HttpPut]
    public IEnumerable<string> UpdatePersonAddress()
    {
        return s;
    }
    [HttpGet]
    public IEnumerable<string> GetPersonAddress()
    {
        return s;
    }
    [HttpDelete]
    public IEnumerable<string> Delete()
    {
        return s;
    }


}
