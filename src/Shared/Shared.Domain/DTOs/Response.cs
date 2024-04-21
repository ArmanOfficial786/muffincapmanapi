namespace Shared.Domain.DTOs;

public class Response<T> where T : class
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public List<ErrorDTO> Errors { get; set; } = new();
    public T? Data { get; set; }
}
