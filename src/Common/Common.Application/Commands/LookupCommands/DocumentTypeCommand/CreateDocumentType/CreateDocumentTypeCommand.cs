namespace Common.Application.Commands.LookupCommands.DocumentTypeCommand.CreateDocumentType;
public class CreateDocumentTypeCommand : IRequest<Response<DocumentTypeViewModel>>
{
    public string NameEng { get; private set; }
    public string NameAlt { get; private set; }
    public bool Required { get; set; }
    public bool HasIssuedBy { get; set; }
    public bool HasIssuedDate { get; set; }
    public DocumentTypeEnum TypeCode { get; set; }
    public string Note { get; set; }


    public CreateDocumentTypeCommand(string nameeng,
        string namealt,
        bool required,
        bool hasIssuedBy,
        bool hasIssuedDate,
        DocumentTypeEnum typeCode,
        string note)
    {
        NameEng = nameeng;
        NameAlt = namealt;
        Required = required;
        HasIssuedBy = hasIssuedBy;
        HasIssuedDate = hasIssuedDate;
        TypeCode = typeCode;
        Note = note;
    }
}
