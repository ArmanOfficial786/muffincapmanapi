namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.UpdateDocumentType;

public class UpdateDocumentTypeCommand : IRequest<Response<DocumentTypeViewModel>>
{
    public Guid Id { get; set; }
    public string NameEng { get; set; }
    public string NameAlt { get; set; }
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    public DocumentTypeEnum TypeCode { get; set; }
    public string? Note { get; set; }
    public string? Sample { get; set; }
    public string? RequiredIf { get; set; }

    public UpdateDocumentTypeCommand(
        Guid id,
        string nameeng,
        string namealt,
        bool required,
        bool hasIssuedBy,
        bool hasIssuedDate,
        DocumentTypeEnum typeCode,
        string? note,
        string? sample,
        string? requiredIf
    )
    {
        Id = id;
        NameEng = nameeng;
        NameAlt = namealt;
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
        TypeCode = typeCode;
        Note = note;
        Sample = sample;
        RequiredIf = requiredIf;
    }
}
