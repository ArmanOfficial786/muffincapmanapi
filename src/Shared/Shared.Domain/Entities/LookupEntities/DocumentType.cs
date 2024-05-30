namespace Shared.Domain.Entities.LookupEntities;

public class DocumentType : BaseLookup
{
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    public DocumentTypeEnum TypeCode { get; set; }
    public string? Note { get; set; }
    public DocumentType(Company company, string nameEng,
        string nameAlt,
        DocumentTypeEnum typeCode,
        Status? status = null,
        bool required = false,
        bool hasIssuedBy = false,
        bool hasIssuedDate = false,        
        string? note = null)
        : base(company, nameEng, nameAlt, status)
    {
        TypeCode = typeCode;
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;        
        Note = note;
    }
    private DocumentType() : base() { }
    public void UpdateDocumentType(string nameEng,
        string nameAlt,
        bool required,
        bool hasIssuedBy,
        bool hasIssuedDate,
        DocumentTypeEnum typeCode,
        string note)
    {
        UpdateDetails(nameEng, nameAlt);
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
        TypeCode = typeCode;
        Note = note;
    }
}
