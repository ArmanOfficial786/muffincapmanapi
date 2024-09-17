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

    [HttpGet("{id}")]
    public async Task<Response<UserRegistrationQueryViewModel>> GetBySubmissionNo(Guid id)
    {
        return await _sender.Send(new GetUserRegistrationByIdQuery(id));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<Response<UserRegistrationQueryViewModel>> Save(
        [FromBody] CreateUserRegistrationCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPost("Submit")]
    public async Task<Response<UserRegistrationQueryViewModel>> Submit(
        [FromBody] SubmitUserRegistrationCommand request
    )
    {
        return await _sender.Send(request);
    }

    [HttpPost("verifyOTP")]
    public async Task<ActionResult<Response<UserRegistrationQueryViewModel>>> VerifyOTP(
        [FromBody] VerifyOTPCommand otp
    )
    {
        return await _sender.Send(otp);
    }
}
