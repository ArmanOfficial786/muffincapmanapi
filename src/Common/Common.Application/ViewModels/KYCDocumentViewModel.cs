namespace Common.Application.ViewModels;

public record KYCDocumentViewModel
{
    public Guid? Id { get; init; }
    public int? SeqNo { get; init; }
    public string DocumentNo { get; init; }
    public string? IssuedBy { get; init; }
    public DateOnly? IssueDate { get; init; }
    public string File { get; init; }
    public Guid? DocumentTypeId { get; init; }

    public KYCDocumentViewModel(
        Guid? id,
        int? seqNo,
        string documentNo,
        string? issuedBy,
        DateOnly? issueDate,
        string file,
        Guid? documentTypeId
    )
    {
        Id = id;
        SeqNo = seqNo;
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
