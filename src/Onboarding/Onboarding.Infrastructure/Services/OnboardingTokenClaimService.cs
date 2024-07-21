using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Security.Domain.Entities;
using Shared.Application.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Shared.Application.Interfaces;
using Shared.Application;

namespace Onboarding.Infrastructure.Services;
public class OnboardingTokenClaimService : ITokenClaimsService
{
    private readonly AppConfig _config;

    public OnboardingTokenClaimService(IOptions<AppConfig> config)
    {
        _config = config.Value;
    }

    public async Task<string> GetTokenAsync(User? user)
    {
        ArgumentNullException.ThrowIfNull(user);
        await Task.Delay(0);
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config.ApiKey);
        var claims = new List<Claim>
        {
        //    new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
        //    new Claim("UserId", user.Id.ToString()),
        //    new Claim("UserName", user.UserName ?? string.Empty),
        //    new Claim("Name", user.FullName ?? string.Empty),
            new Claim("CompanyId", user.Company.Id.ToString()),
        //    new Claim("BranchId", user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Id.ToString()),
        //    new Claim("AgentId", user.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString())
        };

        //foreach (var role in roles)
        //{
        //    claims.Add(new Claim(ClaimTypes.Role, role));
        //}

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
    public async Task<string> GetTokenAsync(TokenInfo? info)
    {
        ArgumentNullException.ThrowIfNull(info);
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config.ApiKey);
        await Task.Delay(0);
        //var user = await _userManager.FindByEmailAsync(email);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, info.Email ?? string.Empty),
            //new Claim("UserId", info.User.Id.ToString()),
            //new Claim("UserName", info.User.UserName ?? string.Empty),
            //new Claim("Name", info.User.FullName ?? string.Empty),
            new Claim("CompanyId", info.CompanyId.ToString()?? string.Empty),
            //new Claim("BranchId", info.User.BranchUsers.Single(bu => bu.ToDate == null).Branch.Id.ToString()),
            //new Claim("AgentId", info.User.BranchUsers.Single(bu => bu.ToDate == null).Branch.Agent.Id.ToString()),
            new Claim("CustomerId", info.CustomerId.ToString() ?? string.Empty),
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
