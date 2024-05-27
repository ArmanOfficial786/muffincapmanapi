namespace Shared.Domain.Entities.LookupEntities;

public class DocumentType : BaseLookup
{
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    public DocumentTypeEnum TypeCode { get; set; }
    public DocumentType(string nameEng,
        string nameAlt,
        Status? status = null,
        bool required=false, 
        bool hasIssuedBy = false,
        bool hasIssuedDate = false) 
        : base(nameEng, nameAlt, status)
    {
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
    }
    private DocumentType() : base() { }
    public void UpdateDocumentType(string nameEng, string nameAlt,bool required, bool hasIssuedBy, bool hasIssuedDate)
    {
        UpdateDetails(nameEng, nameAlt);
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
    }
}
