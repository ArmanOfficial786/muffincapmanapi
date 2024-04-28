public record AuthResponse
{
    public User User { get; init; }
    public string? Token { get; init; }
    public bool Success { get; init; }
    public string Message { get; init; }
}

public record User
{
    public string Name { get; init; }
    public string Email { get; init; }
    public string UserName { get; init; }
}
