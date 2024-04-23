namespace Shared.Domain.DTOs;
public record ErrorDTO(string code, string message)
{
    public string Code { get; private set; } = code;
    public string Message { get; private set; } = message;
}
