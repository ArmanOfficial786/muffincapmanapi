using System.Text;
using System.Security.Cryptography;
using Security.Application.Interfaces;

namespace Security.Infrastructure.Services;

class CryptoService : ICryptoService
{
    public string? Encrypt(string clearText, string encryptionKey)
    {
        try
        {
            byte[] salt = "prajjwal giri"u8.ToArray();

            using (Rfc2898DeriveBytes keyDerivation = new Rfc2898DeriveBytes(encryptionKey, salt, 65536, HashAlgorithmName.SHA1))
            {
                byte[] keyBytes = keyDerivation.GetBytes(32); // 256 bits key

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = keyBytes;
                    aesAlg.IV = keyBytes.Take(16).ToArray(); // First 16 bytes as IV
                    aesAlg.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV))
                    {
                        byte[] clearBytes = Encoding.UTF8.GetBytes(clearText);
                        byte[] encryptedBytes = encryptor.TransformFinalBlock(clearBytes, 0, clearBytes.Length);
                        return Convert.ToBase64String(encryptedBytes);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        return null;
    }

    public string? Decrypt(string encryptedText, string encryptionKey)
    {
        try
        {
            byte[] salt = "prajjwal giri"u8.ToArray();

            using (Rfc2898DeriveBytes keyDerivation = new Rfc2898DeriveBytes(encryptionKey, salt, 65536, HashAlgorithmName.SHA1))
            {
                byte[] keyBytes = keyDerivation.GetBytes(32); // 256 bits key

                using (Aes aesAlg = Aes.Create())
                {
                    aesAlg.Key = keyBytes;
                    aesAlg.IV = keyBytes.Take(16).ToArray(); // First 16 bytes as IV
                    aesAlg.Padding = PaddingMode.PKCS7;

                    using (ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
                    {
                        byte[] encryptedBytes = Convert.FromBase64String(encryptedText);
                        byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                        return Encoding.UTF8.GetString(decryptedBytes);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
        }
        return null;
    }
}
