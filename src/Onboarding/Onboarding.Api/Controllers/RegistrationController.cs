using Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;

namespace Onboarding.Api.Controllers;

[ApiController]
[Route("onboarding/[controller]")]
//[Authorize]
public class RegistrationController : ControllerBase
{
    private ISender _sender;


    public RegistrationController(ISender sender)
    {
        _sender = sender;
    }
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
    public async Task<Response<List<UserRegistrationQueryViewModel>>> Save([FromBody] CreateUserRegistrationCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPut]
    public async Task<Response<UserRegistrationQueryViewModel>> Submit([FromBody] SubmitUserRegistrationCommand request)
    {
        return await _sender.Send(request);
    }

    [HttpPost("{userId}")]
    public  async Task<ActionResult<Response<string>>> GetOTP(GenerateOTPCommand req)
    {
        return await _sender.Send(req);
    }
}
