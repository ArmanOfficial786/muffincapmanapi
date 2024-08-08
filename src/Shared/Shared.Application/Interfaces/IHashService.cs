namespace Shared.Application.Interfaces;
public interface IHashService
{
    string GetSHA256Hash(string text);
}
