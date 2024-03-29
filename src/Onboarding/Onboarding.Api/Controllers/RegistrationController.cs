using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

    [HttpGet(Name = "GetData")]
    public IEnumerable<string> Get()
    {
        return Summaries;
    }
}
