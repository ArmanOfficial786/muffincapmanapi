using Shared.Application.ViewModel.CommandViewModels;

namespace Onboarding.Api.Controllers;

[ApiController]
[Route("onboarding/[controller]")]
[Authorize]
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
    [AllowAnonymous]
    public async Task<Response<UserRegistrationQueryViewModel>> Save([FromBody] CreateUserRegistrationCommand request)
    {
        return await _sender.Send(request);
    }
    [HttpPost("Submit/{submissionNo}")]
    public async Task<Response<UserRegistrationQueryViewModel>> Submit(long submissionNo)
    {
        return await _sender.Send(new SubmitUserRegistrationCommand(submissionNo));
    }
    [HttpGet("verifyOTP")]
    public async Task<ActionResult<Response<string>>> VerifyOTP([FromQuery] VerifyOTPCommand request)
    {
        return await _sender.Send(request);
    }

}
