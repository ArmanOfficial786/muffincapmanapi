namespace Shared.Application.ViewModels.CommonViewModels;

public record RelationTypeViewModel : LookupViewModel
{
    public RelativeTypeEnum RelativeTypeCode { get; set; }
    public Gender Gender { get; set; }

    public RelationTypeViewModel(
        Guid id,
        string nameEng,
        string nameAlt,
        Status status,
        RelativeTypeEnum relativeTypeCode
    )
        : base(id, nameEng, nameAlt, status)
    {
        RelativeTypeCode = relativeTypeCode;
    }

    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<RelationType, RelationTypeViewModel>();
        }
    }
}
