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

    public async Task<string> GetTokenAsync(User? user)
    {
        ArgumentNullException.ThrowIfNull(user);
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config.ApiKey);
        //var user = await _userManager.FindByEmailAsync(email);
        var roles = await _userManager.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
            new Claim("UserId", user.Id.ToString()),
            new Claim("UserName", user.UserName ?? string.Empty),
            new Claim("Name", user.FullName ?? string.Empty),
            new Claim("CompanyId", user.Company.Id.ToString()),
            new Claim("BranchId", user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Id.ToString()),
            new Claim("AgentId", user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString())           
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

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
