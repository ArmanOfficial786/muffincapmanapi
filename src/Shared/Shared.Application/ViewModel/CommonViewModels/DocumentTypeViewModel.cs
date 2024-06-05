namespace Shared.Application.ViewModel.CommonViewModels;
public record DocumentTypeViewModel : LookupViewModel
{
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    public DocumentTypeEnum TypeCode { get; set; }
    public string? Note { get; set; }
    public DocumentTypeViewModel(Guid id,
        string nameEng,
        string nameAlt,
        bool required,
        bool hasIssuedBy,
        bool hasIssuedDate,
        Status status,
        DocumentTypeEnum typeCode,
        string? note)
        : base(id, nameEng, nameAlt, status)
    {
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
        TypeCode = typeCode;
        Note = note;
    }
    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<DocumentType, DocumentTypeViewModel>();

        }
    }


}
