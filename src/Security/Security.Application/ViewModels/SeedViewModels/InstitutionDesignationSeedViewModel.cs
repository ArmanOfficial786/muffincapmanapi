namespace Security.Application.ViewModels.SeedViewModels;
public class InstitutionDesignationSeedViewModel : LookupSeedViewModel
{
    public string Description { get; set; }
    public InstitutionDesignationSeedViewModel(
        string nameEng,
        string nameAlt,
        string description
    ) : base(nameEng, nameAlt)
    {
        Description = description;
    }
}
