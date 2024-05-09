using Onboarding.Application.Commands.UserRegistrationCommands.CreateUserRegistration;
using Onboarding.Application.Queries.UserRegistrationQueries.GetAllUserRegistration;
using Onboarding.Application.Queries.UserRegistrationQueries.GetUserRegistrationById;
using Shared.Application.ViewModel.CommandViewModels;
using Shared.Application.ViewModel.QueryViewModels;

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
    public async Task<Response<List<UserRegistrationQueryViewModel>>> Get()
    {
        return await _sender.Send(new GetAllUserRegistrationQuery());
    }
    [HttpGet("{SubmissionNo}")]
    public async Task<Response<UserRegistrationQueryViewModel>> GetBySubmissionNo(long submissionNo)
    {
        return await _sender.Send(new GetUserRegistrationByIdQuery(submissionNo));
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
