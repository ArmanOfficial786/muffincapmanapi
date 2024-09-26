using Shared.Application.Interfaces;

namespace Common.Api.Controllers.Common;

[ApiController]
[Authorize]
[Route("common/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;
    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost]
    public async Task<ActionResult<Response<string>>> UploadFile([FromForm] FileUploadViewModel fileUpload)
    {
        return await _fileService.UploadFile(fileUpload.File);
    }

    [HttpPut]
    public async Task<ActionResult<Response<string>>> ReplaceFile([FromForm] FileReplaceViewModel fileReplace)
    {
        return await _fileService.ReplaceFile(fileReplace.File, fileReplace.OldName);
    }

    [HttpDelete]
    public async Task<ActionResult<Response<string>>> DeleteFile([FromBody] FileViewModel fileDelete)
    {
        return await _fileService.DeleteFile(fileDelete.FileName);
    }

    [HttpPost("GetFile")]
    public async Task<ActionResult<Response<FileContentResult>>> GetFile([FromBody] FileViewModel fileGet)
    {
        try
        {
            var res = await _fileService.GetFile(fileGet.FileName);
            return File(res, MimeTypes.GetByExtension(Path.GetExtension(fileGet.FileName)));
        }
        catch(Exception ex)
        {
            return Response<FileContentResult>.FailureResponse(Errors.Exception(ex));
        }
    }

    [HttpPost("GetFileForOffice")]
    public async Task<ActionResult<Response<FileContentResult>>> GetFileForOffice([FromBody] FileViewModel fileGet)
    {
        try
        {
            var res = await _fileService.GetFileForOffice(fileGet.FileName);
            return File(res, MimeTypes.GetByExtension(Path.GetExtension(fileGet.FileName)));
        }
        catch (Exception ex)
        {
            return Response<FileContentResult>.FailureResponse(Errors.Exception(ex));
        }
    }

    [HttpPost("UploadFilePublic")]
    public async Task<ActionResult<Response<string>>> UploadFilePublic([FromForm] FileUploadViewModel fileUpload)
    {
        return await _fileService.UploadFilePublic(fileUpload.File);
    }

    [HttpPut("ReplaceFilePublic")]
    public async Task<ActionResult<Response<string>>> ReplaceFilePublic([FromForm] FileReplaceViewModel fileReplace)
    {
        return await _fileService.ReplaceFilePublic(fileReplace.File, fileReplace.OldName);
    }

    [HttpPost("GetFilePublic")]
    public async Task<ActionResult<Response<FileContentResult>>> GetFilePublic([FromBody] FileViewModel fileGet)
    {
        try
        {
            var res = await _fileService.GetFilePublic(fileGet.FileName);
            return File(res, MimeTypes.GetByExtension(Path.GetExtension(fileGet.FileName)));
        }
        catch (Exception ex)
        {
            return Response<FileContentResult>.FailureResponse(Errors.Exception(ex));
        }
    }
}
