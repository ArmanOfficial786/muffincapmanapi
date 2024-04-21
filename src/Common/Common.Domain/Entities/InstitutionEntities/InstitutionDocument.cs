namespace Common.Domain.Entities.InstitutionEntities;

public class InstitutionDocument : BaseInstitutionDocument
{
    public InstitutionDocument( int seqNo, DocumentType documentType, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file)
    : base( seqNo, documentType, documentNo, issuedBy, issueDate, file)
    {

    }
    private InstitutionDocument() { }

}
