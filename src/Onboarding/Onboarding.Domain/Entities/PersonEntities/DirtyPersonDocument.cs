
using Common.Domain.Entities.LookupEntities;
using Common.Domain.Entities.PersonEntities;

namespace Onboarding.Domain.Entities.PersonEntities;

#pragma warning disable S2094
internal class DirtyPersonDocument : PersonDocument
{
    public DirtyPersonDocument(Guid personId, int documentTypeId, string? documentNo, string? issuedBy, DateOnly? issueDate, string? file, DocumentType documentType, Person person) : base(personId, documentTypeId, documentNo, issuedBy, issueDate, file, documentType, person)
    {
    }
}
