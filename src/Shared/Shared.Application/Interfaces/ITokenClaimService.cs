namespace Shared.Application.Interfaces;
public interface ITokenClaimsService
{
    string GetToken(TokenInfo? info);
}
