using Microsoft.AspNetCore.Http;

namespace Shared.Application.ViewModels.CommonViewModels;
public class FileUploadViewModel
{
    public IFormFile File { get; set; }

    public FileUploadViewModel(IFormFile file)
    {
        File = file;
    }

    public FileUploadViewModel()
    {
        File = default!;
    }
}
