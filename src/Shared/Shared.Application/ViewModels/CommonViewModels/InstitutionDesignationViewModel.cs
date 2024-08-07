namespace Shared.Application.ViewModels.CommonViewModels;
public record InstitutionDesignationViewModel : LookupViewModel
{
    public string? Description { get; set; }

    public InstitutionDesignationViewModel(Guid id, string nameEng, string nameAlt, string description, Status status) : base(id, nameEng, nameAlt, status)
    {
        Description = description;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<InstitutionDesignation, InstitutionDesignationViewModel>();
        }
    }
}
