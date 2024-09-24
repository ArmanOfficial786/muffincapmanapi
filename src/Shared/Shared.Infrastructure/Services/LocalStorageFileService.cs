using Microsoft.AspNetCore.Http;

namespace Shared.Infrastructure.Services;
public class LocalStorageFileService : IFileService
{
    private readonly AppConfig _appConfig;
    private readonly ICurrentUserService _currentUserService;
    public LocalStorageFileService(IOptions<AppConfig> appOptions, ICurrentUserService currentUserService)
    {
        _appConfig = appOptions.Value;
        _currentUserService = currentUserService;

    }

    public async Task<bool> DeleteFile(string fileId)
    {
        try
        {
            if (HasAccess(fileId))
            {
                await Task.Delay(0);
                string path = Path.Combine(_appConfig.FileUploadTarget, fileId);
                File.Delete(path);
                return true;
            }
            else
            {
                throw new UnauthorizedAccessException();
            }
        }
        catch
        {
            return false;
        }
    }

    public async Task<byte[]> GetFile(string fileName)
    {
        try
        {
            if (HasAccess(fileName))
            {
                string path = Path.Combine(_appConfig.FileUploadTarget, fileName);
                return await File.ReadAllBytesAsync(path);
            }
            else
            {
                throw new UnauthorizedAccessException();
            }
        }
        catch(FileNotFoundException)
        {
            throw new Exception("File already deleted.");
        }
        catch
        {  
            throw;
        }
    }

    public async Task<string> ReplaceFile(IFormFile file, string oldName)
    {
        try
        {
            if (HasAccess(oldName))
            {
                return await SaveFile(file, oldName);
            }
            else
            {
                throw new UnauthorizedAccessException();
            }
        }
        catch
        {
            throw;
        }
    }

    public async Task<string> UploadFile(IFormFile file)
    {
        try
        {
            string userId = _currentUserService.UserName ?? throw new UnauthorizedAccessException();
            _ = Directory.CreateDirectory(_appConfig.FileUploadTarget);
            string fileName = userId + "_" + Guid.NewGuid() + Path.GetExtension(file.FileName);
            return await SaveFile(file, fileName);
        }
        catch
        {
            throw;
        }
    }

    private async Task<string> SaveFile(IFormFile file, string fileName)
    {
        string filePath = Path.Combine(_appConfig.FileUploadTarget, fileName);
        using (var stream = File.Create(filePath))
        {
            await file.CopyToAsync(stream);
        }
        return fileName;
    }

    private bool HasAccess(string fileName)
    {
        string fileOwnerId = fileName.Split("_")[0];
        return fileOwnerId == _currentUserService.UserName;
    }

    public async Task<byte[]> GetFileForOffice(string fileName)
    {
        try
        {
            //if (HasAccess(fileName))  TODO: find way to authorize office users but not client users
            //{
                string path = Path.Combine(_appConfig.FileUploadTarget, fileName);
                return await File.ReadAllBytesAsync(path);
            //}
            //else
            //{
            //    throw new UnauthorizedAccessException();
            //}
        }
        catch (FileNotFoundException)
        {
            throw new Exception("File already deleted.");
        }
        catch
        {
            throw;
        }
    }
}
