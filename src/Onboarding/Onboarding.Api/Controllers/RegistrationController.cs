namespace Onboarding.Api.Controllers;

[ApiController]
[Route("onboarding/[controller]")]
[Authorize]
public class RegistrationController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };


    public RegistrationController()
    {
    }
    //get by id to check if it already exists!
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return Summaries;
    }
    [HttpPost]
    public IEnumerable<string> Save()
    {
        return Summaries;
    }
    [HttpPut]
    public IEnumerable<string> Update()
    {
        return Summaries;
    }
}
