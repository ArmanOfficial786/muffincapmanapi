using Microsoft.AspNetCore.Http;

namespace Shared.Application.Interfaces;
public interface IFileService
{
    Task<bool> DeleteFile(string fileId);
    Task<byte[]> GetFile(string fileName);
    Task<byte[]> GetFileForOffice(string fileName);
    Task<string> ReplaceFile(IFormFile file, string oldName);
    Task<string> UploadFile(IFormFile file);
}
