using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Application;
using Shared.Application.Configuration;

namespace Onboarding.Infrastructure.Services;
public class OnboardingTokenClaimService : ITokenClaimsService
{
    private readonly AppConfig _config;

    public OnboardingTokenClaimService(IOptions<AppConfig> config)
    {
        _config = config.Value;
    }

    /// <summary>
    /// Generates Token for User Registration Client Reg / Login
    /// </summary>
    /// <param name="info">Token Information</param>
    /// <returns></returns>
    public string GetToken(TokenInfo? info)
    {
        ArgumentNullException.ThrowIfNull(info);
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config.ApiKey);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, info.Email ?? string.Empty),
            new Claim("UserId", info.UserId.ToString() ?? string.Empty),
            new Claim("UserName", info.UserName ?? string.Empty),
            new Claim("CompanyId", info.CompanyId.ToString()?? string.Empty),
            new Claim("CustomerId", info.CustomerId.ToString() ?? string.Empty),
            new Claim("ProfilePhoto", info.ProfilePhoto?.ToString() ?? string.Empty),
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _config.ApiURL,
            Audience = _config.WebURL,
            Subject = new ClaimsIdentity(claims.ToArray()),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
