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
        try
        {
            var res = await _fileService.UploadFile(fileUpload.File);
            return Response<string>.SuccessResponse(res, Messages.UploadedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    [HttpPut]
    public async Task<ActionResult<Response<string>>> ReplaceFile([FromForm] FileReplaceViewModel fileReplace)
    {
        try
        {
            var res = await _fileService.ReplaceFile(fileReplace.File, fileReplace.OldName);
            return Response<string>.SuccessResponse(res, Messages.UpdatedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
    }

    [HttpDelete]
    public async Task<ActionResult<Response<string>>> DeleteFile([FromBody] FileViewModel fileDelete)
    {
        try
        {
            var res = await _fileService.DeleteFile(fileDelete.FileName);
            return Response<string>.SuccessResponse(res.ToString(), Messages.DeletedSuccessfully);
        }
        catch (Exception ex)
        {
            return Response<string>.FailureResponse(Errors.Exception(ex));
        }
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
}
