namespace Onboarding.Application.Extensions;

public static class DirtyPersonExtension
{
    public static Person ToCleanPerson(this DirtyPerson dirtyPerson)
    {
        Person person =
            new(
                dirtyPerson.FirstName,
                dirtyPerson.MiddleName,
                dirtyPerson.LastName,
                dirtyPerson.Gender,
                dirtyPerson.Dob,
                dirtyPerson.Photo,
                dirtyPerson.Boid
            );

        foreach (var address in dirtyPerson.Addresses)
        {
            var Addresses = new PersonAddress(
                address.AddressType,
                address.Country,
                address.Province,
                address.StateName,
                address.City,
                address.District,
                address.Municipality,
                address.Ward,
                address.AddressLine1,
                address.AddressLine2
            );
            person.AddAddresses(Addresses);
        }
        foreach (var contact in dirtyPerson.Contacts)
        {
            if (contact.ToDate == null)
            {
                var Contacts = new PersonContact(
                    contact.SeqNo,
                    contact.ContactType,
                    contact.ContactValue,
                    contact.Country
                );
                person.AddContact(Contacts);
            }
        }
        foreach (var document in dirtyPerson.Documents)
        {
            if (document.ToDate == null)
            {
                var Documents = new PersonDocument(
                    document.DocumentNo,
                    document.IssuedBy,
                    document.IssueDate,
                    document.File,
                    document.DocumentType
                );
                person.AddDocument(Documents);
            }
        }
        foreach (var occupation in dirtyPerson.Occupations)
        {
            if (occupation.ToDate == null)
            {
                var Occupations = new PersonOccupation(
                    occupation.SeqNo,
                    occupation.AnnualIncome,
                    occupation.Occupation
                );
                person.AddOccupation(Occupations);
            }
        }
        foreach (var relative in dirtyPerson.Relatives)
        {
            var Relative = new PersonRelative(
                relative.Nominee,
                relative.Relative.ToCleanPerson(),
                relative.RelationType
            );
            person.AddRelative(Relative);
        }
        return person;
    }
}
