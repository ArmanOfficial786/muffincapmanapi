using Security.Application.Interfaces;
using Security.Application.ViewModels;
using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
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
        var result = await _authService.Login(credentials.Username, credentials.Password, credentials.CompanyId);

        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [HttpPost("resetPassword")]
    public async Task<ActionResult<Response<string>>> ResetPassword([FromBody] ResetPasswordViewModel resetPassword)
    {
        var result = await _authService.ResetPassword(resetPassword.Token, resetPassword.Password, resetPassword.Username);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("setPassword")]
    public async Task<ActionResult<Response<string>>> SetPassword([FromBody] ResetPasswordViewModel resetPassword)
    {
        var result = await _authService.SetPassword(resetPassword.Token, resetPassword.Password, resetPassword.Username);

        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("forgotPassword")]
    public async Task<ActionResult<Response<string>>> ForgotPassword([FromBody] ForgotPasswordViewModel forgotPassword)
    {
        var result = await _authService.ForgotPassword(forgotPassword.Username);

        return result.Success ? Ok(result) : BadRequest(result);
    }
}
