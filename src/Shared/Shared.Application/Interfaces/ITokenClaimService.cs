using Security.Domain.Entities;

namespace Shared.Application.Interfaces;
public interface ITokenClaimsService
{
    Task<string> GetTokenAsync(TokenInfo? info);
}
