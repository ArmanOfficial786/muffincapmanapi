namespace Security.Application.Interfaces;
public interface ICryptoService
{
    public string? Encrypt(string clearText, string encryptionKey);
    public string? Decrypt(string encryptedText, string encryptionKey);
}
