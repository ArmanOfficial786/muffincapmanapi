using Shared.Application.Interfaces;
using Shared.Domain.DTOs;

namespace Api.Office.Utils;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }
    public Guid UserId => Guid.Parse(GetClaimValue("UserId"));
    public string UserName => GetClaimValue("UserName");
    public int? CompanyId => int.Parse(GetClaimValue("CompanyId"));

    // public UserInfo UserInfo => !string.IsNullOrEmpty(GetClaimValue("LoginInfo")) ? EncryptionHelper.Decrypt<UserInfo>(GetClaimValue("LoginInfo")) : null;
    public UserInfo UserInfo => new(UserId, UserName, GetClaimValue("Name"));

    private string GetClaimValue(string claimType)
    {
        return (_httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false)
            ? _httpContextAccessor.HttpContext?.User?.Claims.Single(c => c.Type == claimType).Value ?? string.Empty
            : string.Empty;
    }
}
