using Security.Application.Interfaces;
using Security.Application.ViewModels;

namespace Onboarding.Api.Controllers;

[ApiController]
[Route("OpenEnd/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginViewModel credentials)
    {
        var result = await _authService.Login(credentials.Username, credentials.Password);

        return result.Success ? Ok(result) : Unauthorized(result);
    }
}
