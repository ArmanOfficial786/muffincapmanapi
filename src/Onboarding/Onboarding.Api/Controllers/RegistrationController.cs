namespace Onboarding.Api.Controllers;

[ApiController]
[Route("[controller]")]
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
    [HttpGet(Name = "GetData")]
    public IEnumerable<string> Get()
    {
        return Summaries;
    }
    [HttpPost(Name = "SaveData")]
    public IEnumerable<string> Save()
    {
        return Summaries;
    }
    [HttpPut(Name = "UpdateData")]
    public IEnumerable<string> Update()
    {
        return Summaries;
    }
}
