using System.ComponentModel.DataAnnotations;

namespace Shared.Application.ViewModels.CommonViewModels;
public class FileViewModel
{
    [Required]
    public string FileName { get; set; }

    public FileViewModel()
    {
        FileName = string.Empty;
    }
}
