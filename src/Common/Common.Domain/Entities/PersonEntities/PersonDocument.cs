using Common.Domain.Entities.LookupEntities;

namespace Common.Domain.Entities.PersonEntities;

public class PersonDocument
{
    public Guid PersonId { get; set; }

    public int DocumentTypeId { get; set; }

    public string? DocumentNo { get; set; }

    public string? IssuedBy { get; set; }

    public DateOnly? IssueDate { get; set; }

    public string? File { get; set; }

    public virtual DocumentType DocumentType { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
