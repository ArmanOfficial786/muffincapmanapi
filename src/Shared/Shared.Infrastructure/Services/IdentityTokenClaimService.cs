using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Application.Configuration;
using Shared.Application.Interfaces;

namespace Shared.Infrastructure.Services;
public class IdentityTokenClaimService : ITokenClaimsService
{

    private readonly UserManager<User> _userManager;
    private readonly AppConfig _config;

    public IdentityTokenClaimService(UserManager<User> userManager, IOptions<AppConfig> config)
    {
        _userManager = userManager;
        _config = config.Value;
    }

    public async Task<string> GetTokenAsync(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config.ApiKey);
        //var user = await _userManager.FindByEmailAsync(email);
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim> { new Claim(ClaimTypes.Email, user.Email ?? string.Empty) };
        claims.Add(new Claim(ClaimTypes.Name, user.UserName ?? string.Empty));
        claims.Add(new Claim("UserId", user.Id.ToString()));
        claims.Add(new Claim("UserName", user.Email ?? string.Empty));
        claims.Add(new Claim("Name", user.FullName ?? string.Empty));
        claims.Add(new Claim("Company", user.Company.Id.ToString()));

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Issuer = _config.Issuer,
            Audience = _config.Audience,
            Subject = new ClaimsIdentity(claims.ToArray()),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
