using System.Security.Cryptography;
using System.Text;

namespace Shared.Infrastructure.Services;
public class HashService : IHashService
{
    public string GetSHA256Hash(string text)
    {
        byte[] textToByte = Encoding.UTF8.GetBytes(text);
        byte[] hashedByte = SHA256.HashData(textToByte);
        string hash = Convert.ToHexString(hashedByte);
        return hash;
    }
}
