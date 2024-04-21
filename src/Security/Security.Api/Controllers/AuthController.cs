using Shared.Domain.DTOs;

namespace Security.Api.Controllers;

[ApiController]
[Route("security/[controller]")]
[Authorize]
public class AuthController : ControllerBase
{

    [HttpPost]
    public AuthorizationResult<AuthResponse> save()
    {
        return AuthorizationResult.
    }
}
