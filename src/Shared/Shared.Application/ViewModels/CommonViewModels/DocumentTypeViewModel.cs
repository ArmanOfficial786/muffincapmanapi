namespace Shared.Application.ViewModels.CommonViewModels;
public record DocumentTypeViewModel : LookupViewModel
{
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    public DocumentTypeEnum TypeCode { get; set; }
    public string? Note { get; set; }
    public string? Sample { get; set; }
    public DocumentTypeViewModel(
        Guid id,
        string nameEng,
        string nameAlt,
        bool required,
        bool hasIssuedBy,
        bool hasIssuedDate,
        Status status,
        DocumentTypeEnum typeCode,
        string? note,
        string? sample)
        : base(id, nameEng, nameAlt, status)
    {
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
        TypeCode = typeCode;
        Note = note;
        Sample = sample;
    }
    private class Mapping : Profile
    {
        public Mapping()
        {
            _ = CreateMap<DocumentType, DocumentTypeViewModel>();
        }
    }
}
