namespace Onboarding.Application.Extensions;
public static class DirtyInstutionExtensions
{
    public static Institution ToCleanInstitution(this DirtyInstitution dirtyInstitution)
    {
        Institution institution = new(dirtyInstitution.Name,
            dirtyInstitution.Boid,
            dirtyInstitution.TelNo,
            dirtyInstitution.Pan
        );
        foreach (var address in dirtyInstitution.InstitutionAddresses)
        {
            var Addresses = new InstitutionAddress(address.AddressType,
                address.Country,
                address.Province,
                address.StateName,
                address.City,
                address.Municipality,
                address.WardNo,
                address.AddressLine1,
                address.AddressLine2
                );

            institution.AddAddress(Addresses);
        }
        foreach (var contact in dirtyInstitution.InstitutionContacts)
        {
            var Contacts = new InstitutionContact(contact.SeqNo,
                contact.ContactType,
                contact.ContactValue,
                contact.Country);
            institution.AddContact(Contacts);
        }
        foreach (var document in dirtyInstitution.InstitutionDocuments)
        {
            var Documents = new InstitutionDocument(document.SeqNo,
                document.DocumentType,
                document.DocumentNo,
                document.IssuedBy,
                document.IssueDate,
                document.File);
            institution.AddDocument(Documents);
        }
        foreach (var contactPerson in dirtyInstitution.InstitutionContactPersons)
        {
            var instContactPerson = new InstitutionContactPerson(contactPerson.SeqNo,
                contactPerson.Person.ToCleanPerson(),
                contactPerson.InstitutionDesignation);
            institution.AddInstitutionContactPerson(instContactPerson);
        }
        return institution;
    }

}
