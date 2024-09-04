namespace Common.Application.ViewModel;
public record KYCDocumentViewModel
{
    public string DocumentNo { get; init; }
    public string? IssuedBy { get; init; }
    public DateOnly? IssueDate { get; init; }
    public string File { get; init; }
    public Guid DocumentTypeId { get; init; }
    public KYCDocumentViewModel(string documentNo, string issuedBy, DateOnly issueDate, string file, Guid documentTypeId)
    {
        DocumentNo = documentNo;
        IssuedBy = issuedBy;
        IssueDate = issueDate;
        File = file;
        DocumentTypeId = documentTypeId;
    }
}
