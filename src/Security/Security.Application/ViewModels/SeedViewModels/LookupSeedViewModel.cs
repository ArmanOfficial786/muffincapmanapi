namespace Security.Application.ViewModels.SeedViewModels;
public class LookupSeedViewModel
{
    public string NameEng {  get; set; }
    public string NameAlt { get; set; }
    public LookupSeedViewModel(string nameEng, string nameAlt)
    {
        NameEng = nameEng;
        NameAlt = nameAlt;
    }
}
