using Onboarding.Application.Commands.UserRegistrationCommands.OTPCommands.GenerateOTP;
namespace Onboarding.Api.Controllers;
[ApiController]
[Route("onboarding/[controller]")]
[Authorize]
public class OTPController : ControllerBase
{
    private readonly ISender _sender;
    public OTPController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<ActionResult<Response<string>>> GetOTP(GenerateOTPCommand req)
    {
        return await _sender.Send(req);
    }
    [HttpGet("{otp}")]
    public async Task<ActionResult<Response<string>>> VerifyOTP(string otp)
    {
        return await _sender.Send(new VerifyOTPCommand(otp));
    }
}
