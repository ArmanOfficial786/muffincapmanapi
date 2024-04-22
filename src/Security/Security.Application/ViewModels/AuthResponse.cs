using Shared.Domain.Constants;

namespace Security.Application.ViewModels;
public record AuthResponse
{
    public User? User { get; init; }
    public string? Token { get; init; }
    public bool Success { get; init; }
    public string? Message { get; init; }

    public static AuthResponse SuccessResponse(User user, string token)
    {
        return new()
        {
            User = user,
            Success = true,
            Token = token
        };
    }

    public static AuthResponse Failure()
    {
        return new()
        {
            Success = false,
            Message = Messages.InvalidLogin,
        };
    }
}

public record User
{
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? UserName { get; init; }
    public User(string? name, string? email, string? userName)
    {
        Name = name;
        Email = email;
        UserName = userName;
    }
}
