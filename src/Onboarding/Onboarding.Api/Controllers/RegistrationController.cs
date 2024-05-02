using Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
using Shared.Application.ViewModel.CommandViewModels;

namespace Onboarding.Api.Controllers;

[ApiController]
[Route("onboarding/[controller]")] 
public class RegistrationController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
    private ISender _sender;


    public RegistrationController(ISender sender)
    {
        _sender = sender;
    }
    //get by id to check if it already exists!
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return Summaries;
    }
    [HttpPost]
    public async Task<Response<UserRegistrationViewModel>> Save([FromBody] CreateUserRegistrationCommand request)
    {
        return await _sender.Send(request);//CreateUserRegistrationCommand
    }
    [HttpPut]
    public IEnumerable<string> Update()
    {
        return Summaries;
    }
}
