using Microsoft.AspNetCore.Http;

namespace Shared.Application.ViewModels.CommonViewModels;
public class FileReplaceViewModel
{
    public IFormFile File { get; set; }
    public string OldName { get; set; }
    public FileReplaceViewModel()
    {
        File = default!;
        OldName = string.Empty;
    }
    public FileReplaceViewModel(IFormFile file, string oldName)
    {
        File = file;
        OldName = oldName;
    }
}
